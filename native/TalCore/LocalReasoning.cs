using System.Net;  // ↳ Importiert System.Net
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json
using System.Diagnostics;  // ↳ Importiert System.Diagnostics
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using Bloom;  // ↳ Importiert Bloom

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public enum InferenceProfile { Cpu, Hybrid, Gpu }  // ↳ Definiert die Aufzählung InferenceProfile
// The player owns the server and model. Only the loopback port and a restricted model name
// are configurable. Connection details are device preferences, never read from a save.
public sealed record ModelEndpoint(bool Enabled=false,int Port=8080,string Name="qwen4-35b-a3b",  // ↳ Definiert den Datensatz ModelEndpoint
    InferenceProfile Profile=InferenceProfile.Cpu,int Seconds=60,int ReserveMb=512,int VideoLimitMb=4096)  // ↳ Übernimmt Profile vom Typ InferenceProfile
{  // ↳ Beginn von ModelEndpoint
    public bool LongerGardenAdvice {get;init;}  // ↳ Ohne ausdrückliche Wahl behalten auch ältere Geräteprofile die kurze Wartezeit
    public bool Valid()=>Port is >=1024 and <=65535&&Name is {Length:>0 and <=96}&&  // ↳ Prüft den Dienst unabhängig von der Wartezeit im Gartenfenster
        Name.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '.' or '_' or '/' or ':')&&!Name.Contains("..")&&  // ↳ Ruft Name.All auf
        Seconds is >=1 and <=60&&Enum.IsDefined(Profile)&&ReserveMb is >=128 and <=16384&&VideoLimitMb is >=128 and <=65536;  // ↳ Ergänzt die Deklaration von Valid
}  // ↳ Ende von ModelEndpoint
public readonly record struct MachineLoad(double Cpu,long SpareMb,long? VideoMb=null,double? Graphics=null)  // ↳ Definiert den Datensatz MachineLoad
{  // ↳ Beginn von MachineLoad
    public static MachineLoad Local(double cpu=0,long? video=null,double? graphics=null){  // ↳ Definiert Local mit Rückgabetyp MachineLoad
        var m=GC.GetGCMemoryInfo();  // ↳ Initialisiert m mit GC.GetGCMemoryInfo()
        var available=m.TotalAvailableMemoryBytes-GC.GetTotalMemory(false);  // ↳ Initialisiert available mit m.TotalAvailableMemoryBytes-GC…
        if(m.MemoryLoadBytes>0&&m.HighMemoryLoadThresholdBytes>0)  // ↳ Setzt available auf den kleineren Wert aus (available,m.HighMemoryLoadThresholdBytes-…, falls m.MemoryLoadBytes>0&&m…
            available=Math.Min(available,m.HighMemoryLoadThresholdBytes-m.MemoryLoadBytes);  // ↳ Setzt available auf den kleineren Wert aus (available,m.HighMemoryLoadThresholdBytes-…
        return new(cpu,Math.Max(0,available>>20),video,graphics);  // ↳ Liefert eine neue Instanz mit (cpu,Math.Max(0,available>>20),video…
    }  // ↳ Ende von Local
    // Why this load admits no local request right now, in the player's words. Empty if it does.
    public string Limit(ModelEndpoint ep)=>Restriction(ep).Message;  // ↳ Behält für das Gerät die Meldung mit konkreten Messwerten
    internal (string Resource,string Message) Restriction(ModelEndpoint ep)=>  // ↳ Die isolierte Probe verwendet nur den festen Namen der Grenze
        !ep.Valid()||!double.IsFinite(Cpu)?("Geräteprofil","Geräteprofil ungültig"):  // ↳ Prüft die Eingaben vor der Last
        SpareMb<ep.ReserveMb?("Arbeitsspeicher",$"Arbeitsspeicher knapp · {SpareMb} MiB frei, Reserve {ep.ReserveMb} MiB"):  // ↳ Bewahrt die eingestellte Reserve
        Cpu>=.96?("Prozessor","Prozessor ausgelastet"):  // ↳ Erkennt die Auslastung des Spielprozesses
        ep.Profile==InferenceProfile.Cpu?("",""):  // ↳ Das reine Prozessorprofil erfordert keinen Grafikspeicher
        VideoMb>=ep.VideoLimitMb?("Grafikspeicher",$"Grafikspeicher des Spiels über {ep.VideoLimitMb} MiB"):  // ↳ Vergleicht den erfassten Verbrauch mit der Obergrenze
        Graphics>=.93?("Grafikkarte","Grafikkarte ausgelastet"):("","");  // ↳ Ohne bekannte Überschreitung bleibt die Anfrage möglich
    public int Budget(ModelEndpoint ep,ModelTier level){  // ↳ Definiert Budget mit Rückgabetyp int
        if(Limit(ep)!="")return 0;  // ↳ Liefert 0, falls Limit(ep)!=""
        int tokens=level switch{ModelTier.Small=>320,ModelTier.Balanced=>512,_=>768};  // ↳ Initialisiert tokens mit den passenden Fall für level
        bool graphicsBusy=ep.Profile!=InferenceProfile.Cpu&&(Graphics>.75||VideoMb>ep.VideoLimitMb*.8);  // ↳ Nur GPU und Hybrid nutzen die im Profil einstellbare Grafikgrenze.
        if(Cpu>.75||SpareMb<ep.ReserveMb*2||graphicsBusy)tokens=Math.Min(tokens,320);  // ↳ CPU und Arbeitsspeicher begrenzen weiterhin alle Betriebsarten.
        return tokens;  // ↳ Liefert tokens
    }  // ↳ Ende von Budget
}  // ↳ Ende von MachineLoad
public enum ReplyKind { Native, Local, Cached, Inactive, Budget, Busy, TimedOut, Error, Invalid, Stale, Cancelled }  // ↳ Unterscheidet den Widerruf von einer Frist und erhält alle bisherigen Zahlenwerte
public sealed record MindAnswer(long Ticket,string Choice,string Tone,ReplyKind Kind)  // ↳ Definiert den Datensatz MindAnswer
{  // ↳ Beginn von MindAnswer
    public bool FromModel=>Kind is ReplyKind.Local or ReplyKind.Cached;  // ↳ FromModel liefert Kind is ReplyKind.Local or ReplyKind…
    public string Status=>Kind switch{  // ↳ Status liefert den passenden Fall für Kind
        ReplyKind.Local=>"Lokales Modell · geprüft",ReplyKind.Cached=>"Geprüfte lokale Antwort erneut verwendet",  // ↳ Für ReplyKind.Local gilt "Lokales Modell · geprüft"
        ReplyKind.Budget=>(Reason==""?"Rechenbudget erreicht":Reason)+" · klassische Auswertung",  // ↳ Für ReplyKind.Budget gilt (Reason==""?"Rechenbudget erreicht":Reason…
        ReplyKind.Cancelled=>"Anfrage abgebrochen",ReplyKind.TimedOut=>"Zeitlimit · klassische Auswertung",  // ↳ Nennt den tatsächlichen Ausgang der Anfrage
        ReplyKind.Busy=>"Warteschlange voll · klassische Auswertung",  // ↳ Meldet die fehlende Kapazität getrennt
        ReplyKind.Error=>"Lokaler Dienst nicht erreichbar · klassische Auswertung",  // ↳ Für ReplyKind.Error gilt "Lokaler Dienst nicht erreichbar ·…
        ReplyKind.Invalid=>"Antwort unzulässig · klassische Auswertung",ReplyKind.Stale=>"Angebot abgelaufen · bitte neu anfragen",  // ↳ Für ReplyKind.Invalid gilt "Antwort unzulässig · klassische…
        ReplyKind.Inactive=>"Modell aus · klassische Auswertung",_=>"Klassische Auswertung"};  // ↳ Für ReplyKind.Inactive gilt "Modell aus · klassische Auswertung"
    // Which limit of the device kept the request from the model.
    public string Reason {get;init;}="";  // ↳ Definiert die Eigenschaft Reason vom Typ string
    internal Guid Session {get;init;}  // ↳ Definiert die Eigenschaft Session vom Typ Guid
    internal string State {get;init;}="";  // ↳ Definiert die Eigenschaft State vom Typ string
    internal string Canonical {get;init;}="";  // ↳ Definiert die Eigenschaft Canonical vom Typ string
}  // ↳ Ende von MindAnswer
public sealed record ModelQuery(string Context,string[] Ids,int Tokens,int Priority,ModelEndpoint Device)  // ↳ Definiert den Datensatz ModelQuery
{  // ↳ Beginn von ModelQuery
    internal string Action {get;init;}="";  // ↳ Bestehende Aufträge bestimmen damit die passende Aufgabe.
    internal bool NameRequest {get;init;}  // ↳ Nur der Spielkern kann das gesonderte Antwortformat für Namensideen wählen.
    internal string Brief {get;init;}="";  // ↳ Definiert die Eigenschaft Brief vom Typ string
}  // ↳ Ende von ModelQuery
public interface ILocalInference  // ↳ Definiert die Schnittstelle ILocalInference
{  // ↳ Beginn von ILocalInference
    Task<string> Complete(ModelQuery request,CancellationToken cancellation);  // ↳ Definiert Complete mit Rückgabetyp Task<string>
}  // ↳ Ende von ILocalInference
public sealed class LoopbackChat : ILocalInference  // ↳ Definiert die Klasse LoopbackChat mit ILocalInference
{  // ↳ Beginn von LoopbackChat
    const int Limit=16*1024;  // ↳ Initialisiert Limit mit 16*1024
    static readonly HttpClient http=new(new HttpClientHandler{AllowAutoRedirect=false,UseProxy=false,UseCookies=false}){  // ↳ Initialisiert http mit eine neue Instanz mit (new HttpClientHandler{AllowAutoRedirect…
        Timeout=Timeout.InfiniteTimeSpan,MaxResponseContentBufferSize=Limit  // ↳ Setzt Timeout auf Timeout.InfiniteTimeSpan
    };  // ↳ Ende von Anfangswerte
    // The schema permits line breaks and indentation, and models use them unless asked not to.
    // Every token of the answer costs about half a second on a 12B model without a graphics card.
    static string Instruction(string action,string brief){  // ↳ Definiert Instruction mit Rückgabetyp string
        const string output=" Wähle genau einen Schlüssel aus choices. Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone.";  // ↳ Initialisiert output mit " Wähle genau einen Schlüssel aus choices.…
        if(brief!="")return brief+output;  // ↳ Liefert brief+output, falls brief!=""
        return action switch{  // ↳ Liefert den passenden Fall für action
            "botany.bed"=>"Berate am Beet passend zur Frage. Prüfe Standort, Feuchte und letzte Pflege. Bei Nässe kein Wasser. Ändere keine Mengen."+output,  // ↳ Für "botany.bed" gilt "Berate am Beet passend zur Frage. Prüfe…
            "creative.seat"=>"Wähle den Sitzplatz passend zum Wunsch. Abendlicht braucht eine Leuchte. Vergleiche Schatten, Preis, Material und Weg."+output,  // ↳ Erklärt dem Modell den Zusammenhang zwischen Abendlicht und Leuchte.
            "priority.morning"=>"Welcher erste Schritt passt zur Priorität? Beachte Fristen, Verderb, Trockenheit, Wetter und Wege."+output,  // ↳ Für "priority.morning" gilt "Welcher erste Schritt passt zur…
            _=>"Wähle genau eine erlaubte Option passend zum Ziel. Bei market.counter vertrittst du den Haushalt und schonst dessen Budget. Bei botany.route beachte Trockenheit und Wegzeit. Bei dynamics.outing beachte Wetter und Abwechslung. Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone."  // ↳ Für _ gilt "Wähle genau eine erlaubte Option passend…
        };  // ↳ Ende von Instruction
    }  // ↳ Ende von Instruction
    public async Task<string> Complete(ModelQuery q,CancellationToken token){  // ↳ Definiert Complete mit Rückgabetyp Task<string>
        if(!q.Device.Enabled||!q.Device.Valid()||OperatingSystem.IsBrowser())throw new InvalidOperationException();  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !q.Device.Enabled||!q.Device.Valid(…
        var url=new Uri($"http://127.0.0.1:{q.Device.Port}/v1/chat/completions");  // ↳ Initialisiert url mit ein neues Objekt vom Typ Uri
        object schema=q.NameRequest?NameReply.Schema:new { type="object",properties=new {  // ↳ Nur für eine Namensidee entfällt die bisherige Auswahl aus Handlungskennungen.
            choice=new {type="string",@enum=q.Ids},  // ↳ Ergänzt den Wert für schema
            tone=new {type="string",@enum=new[]{"warm","direct","careful"}}},  // ↳ Ergänzt den Wert für schema
            required=new[]{"choice","tone"},additionalProperties=false };  // ↳ Ergänzt den Wert für schema
        var payload=new{  // ↳ Initialisiert payload mit new{ model=q.Device.Name,stream=false…
            model=q.Device.Name,stream=false,temperature=0,max_tokens=Math.Clamp(q.Tokens/8,40,96),  // ↳ Ergänzt den Wert für payload
            messages=new[]{  // ↳ Ergänzt den Wert für payload
                new {role="system",content=q.NameRequest?NameReply.Instruction:Instruction(q.Action,q.Brief)},  // ↳ Für Namen gilt eine feste Aufgabe ohne Benutzereingaben.
                new {role="user",content=q.Context}},  // ↳ Ergänzt den Wert für payload
            chat_template_kwargs=new {enable_thinking=false},  // ↳ Ergänzt den Wert für payload
            response_format=new{type="json_schema",json_schema=new{name=q.NameRequest?"bloom_name":"bloom_choice",strict=true,schema}}};  // ↳ Trennt den freien Namen von einer erlaubten Spielentscheidung.
        using var req=new HttpRequestMessage(HttpMethod.Post,url){Content=new StringContent(JsonSerializer.Serialize(payload),Encoding.UTF8,"application/json")};  // ↳ Initialisiert req mit ein neues Objekt vom Typ HttpRequestMessage
        using var response=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,token).ConfigureAwait(false);  // ↳ Initialisiert response mit await http.SendAsync(req…
        response.EnsureSuccessStatusCode();  // ↳ Ruft response.EnsureSuccessStatusCode auf
        if(response.Content.Headers.ContentLength>Limit)throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls response.Content.Headers…
        using var body=await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);  // ↳ Initialisiert body mit await response.Content.ReadAsStreamAsync…
        var buffer=new byte[Limit+1];int size=0;  // ↳ Initialisiert buffer mit new byte[Limit+1]
        while(size<=Limit){  // ↳ Wiederholt den Block, solange size<=Limit
            int count=await body.ReadAsync(buffer.AsMemory(size),token).ConfigureAwait(false);  // ↳ Initialisiert count mit await body.ReadAsync(buffer.AsMemory(size)…
            if(count==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls count==0
            size+=count;  // ↳ Ergänzt size um count
        }  // ↳ Ende von while-Schleife
        if(size>Limit)throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls size>Limit
        using var doc=JsonDocument.Parse(buffer.AsMemory(0,size),new(){MaxDepth=12});  // ↳ Initialisiert doc mit JsonDocument.Parse(buffer.AsMemory(0,size)…
        static JsonElement Object(JsonElement entry){  // ↳ Definiert die lokale Funktion Object
            if(entry.ValueKind!=JsonValueKind.Object)throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls entry.ValueKind!=JsonValueKind.Object
            var fields=new HashSet<string>();  // ↳ Initialisiert fields mit ein neues Objekt vom Typ HashSet<string>
            foreach(var field in entry.EnumerateObject())if(!fields.Add(field.Name))throw new InvalidDataException();  // ↳ Verarbeitet jedes field aus entry.EnumerateObject()
            return entry;  // ↳ Liefert entry
        }  // ↳ Ende von Object
        var list=Object(doc.RootElement).GetProperty("choices");  // ↳ Initialisiert list mit Object(doc.RootElement).GetProperty…
        if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength()!=1)throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls list.ValueKind!=JsonValueKind…
        var item=Object(list[0]);  // ↳ Initialisiert item mit Object(list[0])
        if(item.TryGetProperty("finish_reason",out var finish)&&  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls item.TryGetProperty("finish_reason",out…
            (finish.ValueKind!=JsonValueKind.String||finish.GetString() is not ("stop" or "tool_calls")))  // ↳ Ergänzt die Bedingung item.TryGetProperty("finish_reason",out…
            throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        var message=Object(item.GetProperty("message"));  // ↳ Initialisiert message mit Object(item.GetProperty("message"))
        if(message.TryGetProperty("role",out var role)&&  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls message.TryGetProperty("role",out var…
            (role.ValueKind!=JsonValueKind.String||role.GetString()!="assistant"))throw new InvalidDataException();  // ↳ Ergänzt die Bedingung message.TryGetProperty("role",out var role…
        if(message.TryGetProperty("refusal",out var refusal)&&refusal.ValueKind!=JsonValueKind.Null)  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls message.TryGetProperty("refusal",out var…
            throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab
        if(message.TryGetProperty("tool_calls",out var calls)&&calls.ValueKind!=JsonValueKind.Null){  // ↳ Führt den Zweig aus, wenn message.TryGetProperty("tool_calls",out…
            if(calls.ValueKind!=JsonValueKind.Array||calls.GetArrayLength()!=1||  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls calls.ValueKind!=JsonValueKind…
                message.TryGetProperty("content",out var other)&&other.ValueKind!=JsonValueKind.Null&&  // ↳ Verknüpft die Teilausdrücke mit &&
                (other.ValueKind!=JsonValueKind.String||!string.IsNullOrWhiteSpace(other.GetString())))throw new InvalidDataException();  // ↳ Ergänzt die Bedingung calls.ValueKind!=JsonValueKind…
            var fn=Object(Object(calls[0]).GetProperty("function"));  // ↳ Initialisiert fn mit Object(Object(calls[0]).GetProperty…
            if(fn.GetProperty("name").GetString()!=(q.NameRequest?"bloom_name":"bloom_choice"))throw new InvalidDataException();  // ↳ Verwirft einen Werkzeugaufruf aus einem fremden Antwortformat.
            return fn.GetProperty("arguments").GetString()??"";  // ↳ Liefert fn.GetProperty… oder ersatzweise ""
        }  // ↳ Ende von Bedingung message.TryGetProperty…
        if(finish.ValueKind==JsonValueKind.String&&finish.GetString()=="tool_calls")throw new InvalidDataException();  // ↳ Lehnt die Eingabe mit InvalidDataException ab, falls finish.ValueKind==JsonValueKind…
        return message.GetProperty("content").GetString()??"";  // ↳ Liefert message.GetProperty… oder ersatzweise ""
    }  // ↳ Ende von Complete
}  // ↳ Ende von LoopbackChat

public readonly record struct ModelTimes(bool Sent,double? WaitMs,double? ServiceMs);  // ↳ Fehlende Messpunkte bleiben von gemessenen null Millisekunden unterscheidbar
public sealed class ModelTiming  // ↳ Beobachtet genau eine Anfrage ohne Kennungen, Auftragsdaten oder Antwort
{  // ↳ Beginn der flüchtigen Messung
    readonly object gate=new();  // ↳ Hält zusammengehörige Zeitpunkte bei zeitgleichem Widerruf konsistent
    public string? Resource {get;internal set;}  // ↳ Enthält höchstens die vor der Einreihung blockierende Ressource
    long? queued,sent,ended;  // ↳ Verwendet dieselbe monotone Uhr wie die Dienstfrist
    internal void Queue(long start){lock(gate)queued=start;}  // ↳ Erst ein tatsächlich belegter Warteplatz erhält eine Startzeit
    internal void Send(CancellationToken token){  // ↳ Markiert die Übergabe an den Anbieter nach Freigabe des Vorgängers
        lock(gate){  // ↳ Eine schon zurückgezogene Anfrage darf nach der Ablesung keinen Versand mehr erhalten
            token.ThrowIfCancellationRequested();  // ↳ Prüft die Rücknahme noch einmal nach Betreten der Sperre
            sent=Stopwatch.GetTimestamp();  // ↳ Die vorbereitende Wartezeit endet unmittelbar vor dem Dienstaufruf
        }  // ↳ Ende der Übergabe
    }  // ↳ Ende der Versandmessung
    internal void End(){lock(gate)ended=Stopwatch.GetTimestamp();}  // ↳ Beendet die Wartezeit vor Versand oder den beobachteten Dienstaufruf
    public ModelTimes Read(){  // ↳ Liefert eine unveränderliche Momentaufnahme für die Oberfläche
        lock(gate){  // ↳ Die Darstellung wartet nie auf das Modell
            double? wait=queued is long start?Stopwatch.GetElapsedTime(start,sent??ended??Stopwatch.GetTimestamp()).TotalMilliseconds:null;  // ↳ Laufende Wartezeit reicht bis zur Ablesung
            double? service=sent is long begin&&ended is long stop?Stopwatch.GetElapsedTime(begin,stop).TotalMilliseconds:null;  // ↳ Ein noch ausstehendes Dienstende darf keine Dauer vortäuschen
            return new(sent.HasValue,wait,service);  // ↳ Vorabsperren und Treffer haben weder Versand noch Zeiten
        }  // ↳ Ende der Ablesung
    }  // ↳ Ende der Momentaufnahme
}  // ↳ Ende der Zeitmessung

// Only bounded immutable data enters the service. The queue, shared client and one worker
// outlive a menu. The cache key includes a non-persisted world nonce and the actor.
public sealed class MindService  // ↳ Definiert die Klasse MindService
{  // ↳ Beginn von MindService
    public const int Capacity=16;  // ↳ Initialisiert Capacity mit 16
    readonly ILocalInference provider;  // ↳ Legt provider vom Typ ILocalInference an
    readonly object gate=new();  // ↳ Initialisiert gate mit eine neue Instanz mit ()
    readonly PriorityQueue<Work,(int,long)> pending=new();  // ↳ Initialisiert pending mit eine neue Instanz mit ()
    readonly Dictionary<string,(long At,string Choice,string Tone)> cache=[];  // ↳ Initialisiert cache mit []
    bool running;  // ↳ Legt running vom Typ bool an
    long sequence;  // ↳ Legt sequence vom Typ long an
    public int Waiting {get{lock(gate)return pending.Count;}}  // ↳ Definiert die Eigenschaft Waiting vom Typ int
    public static MindService Shared {get;}=new(new LoopbackChat());  // ↳ Definiert die Eigenschaft Shared vom Typ MindService
    public MindService(ILocalInference client)=>provider=client;  // ↳ Initialisiert eine Instanz von MindService
    sealed record Work(ModelQuery Request,string Key,MindAnswer Native,CancellationToken Cancellation,  // ↳ Definiert den Datensatz Work
        TaskCompletionSource<MindAnswer> Completion,long Started,ModelTiming? Timing)  // ↳ Behält Ankunftszeit und Abschluss auch bei Abbruch vor dem Versand
    {  // ↳ Beginn des wartenden Auftrags
        internal CancellationTokenRegistration Watch;  // ↳ Beobachtet einen Abbruch ausschließlich bis zur Entnahme
    }  // ↳ Ende des wartenden Auftrags
    void CancelWaiting(Work work){  // ↳ Gibt bei geschlossener Beratung deren Platz direkt wieder frei
        lock(gate){  // ↳ Entscheidet gemeinsam mit Serve, wer für diese Anfrage zuständig ist
            if(!pending.Remove(work,out _,out _))return;  // ↳ Bereits entnommene Aufträge beendet nur der Dienst selbst
        }  // ↳ Lässt neue Anfragen unabhängig von der Rückmeldung zu
        work.Timing?.End();  // ↳ Ein abgemeldeter Warteplatz endet ohne Versand
        work.Completion.TrySetResult(work.Native with{Kind=ReplyKind.Cancelled});  // ↳ Eine zurückgezogene Frage ist keine verstrichene Dienstfrist
    }  // ↳ Ende der Freigabe ohne Modellaufruf
    static MindAnswer Local(MindAnswer fallback,string id,string tone,ReplyKind kind)=>fallback with{  // ↳ Local liefert eine Kopie von fallback mit angepassten Werten
        Choice=id,Tone=tone,Kind=kind,Canonical=id+"/"+tone};  // ↳ Setzt Choice auf id
    internal Task<MindAnswer> Enqueue(ModelQuery q,Guid session,int actor,MindAnswer native,CancellationToken token,bool benchmark=false,ModelTiming? timing=null){  // ↳ Reiht Messungen ohne Zugriff auf den Antwortspeicher ein.
        var raw=Encoding.UTF8.GetBytes($"{session}/{actor}/{native.State}/{q.Device}/{q.Tokens}/{q.Context}");  // ↳ Initialisiert raw mit Encoding.UTF8.GetBytes…
        string key=Convert.ToHexString(SHA256.HashData(raw));  // ↳ Initialisiert key mit Convert.ToHexString(SHA256.HashData(raw))
        lock(gate){  // ↳ Schützt den Zugriff über gate
            if(token.IsCancellationRequested)return Task.FromResult(native with{Kind=ReplyKind.Cancelled});  // ↳ Eine bereits verworfene Frage darf auch keinen gespeicherten Vorschlag übernehmen
            if(!benchmark&&cache.TryGetValue(key,out var hit)&&Stopwatch.GetElapsedTime(hit.At).TotalSeconds<40&&q.Ids.Contains(hit.Choice))  // ↳ Prüft die Wiederverwendung erst für weiterhin gewünschte Antworten
                return Task.FromResult(Local(native,hit.Choice,hit.Tone,ReplyKind.Cached));  // ↳ Liefert Task.FromResult(Local(native,hit.Choice…
            if(pending.Count>=Capacity)return Task.FromResult(native with{Kind=ReplyKind.Busy});  // ↳ Liefert Task.FromResult(native with{Kind=ReplyKind…, falls pending.Count>=Capacity
            TaskCompletionSource<MindAnswer> completion=new(TaskCreationOptions.RunContinuationsAsynchronously);  // ↳ Initialisiert completion mit eine neue Instanz mit (TaskCreationOptions.RunContinuationsAsync…
            Work work=new(q,benchmark?"":key,native,token,completion,Stopwatch.GetTimestamp(),timing);  // ↳ Verknüpft Rücknahme und Antwort mit genau diesem Auftrag
            timing?.Queue(work.Started);  // ↳ Beginnt nach der Prüfung von Kapazität und Zwischenspeicher
            pending.Enqueue(work,(-q.Priority,sequence++));  // ↳ Behält die bisherige Reihenfolge innerhalb der Prioritäten bei
            if(token.CanBeCanceled)work.Watch=token.Register(()=>CancelWaiting(work));  // ↳ Entfernt auch eine während der Einreihung widerrufene Beratung
            if(!running){running=true;_ = Task.Run(Serve);}  // ↳ Führt den Zweig aus, wenn !running
            return completion.Task;  // ↳ Liefert completion.Task
        }  // ↳ Ende von gesperrter Abschnitt
    }  // ↳ Ende von Enqueue
    Task previousCall=Task.CompletedTask;  // ↳ Behält den Dienstplatz auch nach Abbruch bis zum tatsächlichen Ende des Aufrufs.
    static async Task Released(Task call){  // ↳ Wartet nur auf die Freigabe und übernimmt kein Ergebnis aus dem alten Auftrag.
        await call.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);  // ↳ Beobachtet auch verspätete Fehler nach einem Abbruch.
    }  // ↳ Ende von Released
    async Task Serve(){  // ↳ Definiert Serve mit Rückgabetyp Task
        while(true){  // ↳ Wiederholt den Block, solange true
            Work work;  // ↳ Legt work vom Typ Work an
            lock(gate){  // ↳ Schützt den Zugriff über gate
                if(pending.Count==0){running=false;return;}  // ↳ Führt den Zweig aus, wenn pending.Count==0
                work=pending.Dequeue();  // ↳ Übernimmt genau die nächste offene Anfrage
                work.Watch.Unregister();  // ↳ Wartet unter der Sperre nie auf einen bereits laufenden Abbruch
            }  // ↳ Ende von gesperrter Abschnitt
            bool sent=false;  // ↳ Unterscheidet Fehler vor der Übergabe von Rückfällen beim Anbieter
            var result=work.Native;  // ↳ Initialisiert result mit work.Native
            try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
                var remaining=TimeSpan.FromSeconds(work.Request.Device.Seconds)-Stopwatch.GetElapsedTime(work.Started);  // ↳ Initialisiert remaining mit TimeSpan.FromSeconds(work.Request.Device…
                if(remaining<=TimeSpan.Zero||work.Cancellation.IsCancellationRequested)throw new OperationCanceledException();  // ↳ Lehnt die Eingabe mit OperationCanceledException ab, falls remaining<=TimeSpan.Zero||work…
                using var limit=CancellationTokenSource.CreateLinkedTokenSource(work.Cancellation);  // ↳ Initialisiert limit mit CancellationTokenSource…
                limit.CancelAfter(remaining);  // ↳ Ruft limit.CancelAfter mit remaining auf
                await previousCall.WaitAsync(limit.Token).ConfigureAwait(false);  // ↳ Wartet innerhalb der eigenen Frist auf die Freigabe des Dienstes.
                limit.Token.ThrowIfCancellationRequested();  // ↳ Beginnt keinen abgebrochenen Auftrag nach dem Warten.
                work.Timing?.Send(limit.Token);  // ↳ Zählt den Aufruf erst nach der Wartezeit auf den vorherigen Dienstplatz
                sent=true;  // ↳ Der Anbieter wird genau einmal aufgerufen
                string text;  // ↳ Erst die vollständige Rückgabe erreicht die Prüfung der Auswahl
                try{  // ↳ Trennt die Zeit des Anbieters von der anschließenden Auswertung im Kern
                    var call=provider.Complete(work.Request,limit.Token);  // ↳ Startet genau einen Modellaufruf
                    previousCall=Released(call);  // ↳ Hält den Platz unabhängig vom Zeitlimit des Aufrufers
                    text=await call.WaitAsync(limit.Token).ConfigureAwait(false);  // ↳ Gibt bei Abbruch sofort die klassische Wahl zurück
                }finally{  // ↳ Erfasst auch einen vom Anbieter gemeldeten Fehler
                    if(!limit.IsCancellationRequested)work.Timing?.End();  // ↳ Das Ende der eigenen Wartefrist belegt kein Ende im Dienst
                }  // ↳ Ende des beobachteten Aufrufs
                limit.Token.ThrowIfCancellationRequested();  // ↳ Ruft limit.Token.ThrowIfCancellationRequested auf
                if(work.Request.NameRequest){  // ↳ Namensideen benötigen keine Kennung einer Spielhandlung und keinen Tonfall.
                    result=NameReply.Read(text) is {} name?Local(result,name,"direct",ReplyKind.Local):result with{Kind=ReplyKind.Invalid};  // ↳ Weder Vorschlagsnamen noch ungültige Inhalte landen im Antwortspeicher.
                }else if(TryDecode(text,work.Request.Ids,out var id,out var tone)){  // ↳ Für alle bisherigen Anfragen bleibt die vollständige Auswahlprüfung erhalten.
                    result=Local(result,id,tone,ReplyKind.Local);  // ↳ Setzt result auf Local(result,id,tone,ReplyKind.Local)
                    if(work.Key!="")lock(gate){  // ↳ Messwerte verdrängen keine Antworten des Spiels.
                        if(cache.Count>=128)cache.Remove(cache.MinBy(x=>x.Value.At).Key);  // ↳ Entfernt cache.MinBy(x=>x.Value.At).Key aus cache, falls cache.Count>=128
                        cache[work.Key]=(Stopwatch.GetTimestamp(),id,tone);  // ↳ Setzt cache[work.Key] auf (Stopwatch.GetTimestamp(),id,tone)
                    }  // ↳ Ende von gesperrter Abschnitt
                }else result=result with{Kind=ReplyKind.Invalid};  // ↳ Ende von Bedingung TryDecode(text,work.Request.Ids…
            }catch(OperationCanceledException){  // ↳ Trennt den vom Spiel ausgelösten Abbruch vom dienstinternen Zeitlimit
                result=result with{Kind=work.Cancellation.IsCancellationRequested?ReplyKind.Cancelled:ReplyKind.TimedOut};  // ↳ Nur der ursprüngliche Auftrag kennt den Widerruf durch den Aufrufer
            }  // ↳ Ende der Unterscheidung
            catch(Exception e) when(e is not OutOfMemoryException){  // ↳ Behandelt Exception
                result=result with{Kind=e is JsonException or InvalidDataException or KeyNotFoundException?ReplyKind.Invalid:ReplyKind.Error};  // ↳ Setzt result auf eine Kopie von result mit angepassten Werten
            }  // ↳ Ende von Fehlerbehandlung
            if(!sent)work.Timing?.End();  // ↳ Die Dienstfrist kann schon beim Warten auf die vorige Anfrage verstreichen
            work.Completion.TrySetResult(result);  // ↳ Ruft work.Completion.TrySetResult mit result auf
        }  // ↳ Ende von while-Schleife
    }  // ↳ Ende von Serve
    internal static bool TryDecode(string text,string[] allowed,out string choice,out string tone){  // ↳ Definiert TryDecode mit Rückgabetyp bool
        choice=tone="";  // ↳ Setzt choice auf tone=""
        if(text is not {Length:>0 and <=384})return false;  // ↳ Liefert false, falls text is not {Length:>0 and <=384}
        try{  // ↳ Beginnt den Abschnitt mit Fehlerbehandlung
            using var doc=JsonDocument.Parse(text,new(){MaxDepth=3});  // ↳ Initialisiert doc mit JsonDocument.Parse(text,new(){MaxDepth=3})
            var root=doc.RootElement;  // ↳ Initialisiert root mit doc.RootElement
            if(root.ValueKind!=JsonValueKind.Object||root.EnumerateObject().Count()!=2||  // ↳ Liefert false, falls root.ValueKind!=JsonValueKind…
               !root.TryGetProperty("choice",out var c)||c.ValueKind!=JsonValueKind.String||  // ↳ Ergänzt die Bedingung root.ValueKind!=JsonValueKind.Object||root…
               !root.TryGetProperty("tone",out var t)||t.ValueKind!=JsonValueKind.String)return false;  // ↳ Ergänzt die Bedingung root.ValueKind!=JsonValueKind.Object||root…
            choice=c.GetString()!;tone=t.GetString()!;  // ↳ Setzt choice auf c.GetString()!
            return allowed.Contains(choice)&&tone is "warm" or "direct" or "careful";  // ↳ Liefert allowed.Contains(choice)&&tone is "warm"…
        }catch(JsonException){return false;}  // ↳ Ende von geschützter Abschnitt
    }  // ↳ Ende von TryDecode
}  // ↳ Ende von MindService
