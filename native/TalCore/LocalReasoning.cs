using System.Net;
using System.Text;
using System.Text.Json;
using System.Diagnostics;
using System.Security.Cryptography;
using Bloom;

namespace Tal;

public enum InferenceProfile { Cpu, Hybrid, Gpu }
// The player owns the server and model. Only the loopback port and a restricted model name
// are configurable. Connection details are device preferences, never read from a save.
public sealed record ModelEndpoint(bool Enabled=false,int Port=8080,string Name="qwen4-35b-a3b",
    InferenceProfile Profile=InferenceProfile.Cpu,int Seconds=60,int ReserveMb=512,int VideoLimitMb=4096)
{
    public bool Valid()=>Port is >=1024 and <=65535&&Name is {Length:>0 and <=96}&&
        Name.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '.' or '_' or '/' or ':')&&!Name.Contains("..")&&
        Seconds is >=1 and <=60&&Enum.IsDefined(Profile)&&ReserveMb is >=128 and <=16384&&VideoLimitMb is >=128 and <=65536;
}
public readonly record struct MachineLoad(double Cpu,long SpareMb,long? VideoMb=null,double? Graphics=null)
{
    public static MachineLoad Local(double cpu=0,long? video=null,double? graphics=null){
        var m=GC.GetGCMemoryInfo();
        var available=m.TotalAvailableMemoryBytes-GC.GetTotalMemory(false);
        if(m.MemoryLoadBytes>0&&m.HighMemoryLoadThresholdBytes>0)
            available=Math.Min(available,m.HighMemoryLoadThresholdBytes-m.MemoryLoadBytes);
        return new(cpu,Math.Max(0,available>>20),video,graphics);
    }
    // Why this load admits no local request right now, in the player's words. Empty if it does.
    public string Limit(ModelEndpoint ep)=>!ep.Valid()||!double.IsFinite(Cpu)?"Geräteprofil ungültig":
        SpareMb<ep.ReserveMb?$"Arbeitsspeicher knapp · {SpareMb} MiB frei, Reserve {ep.ReserveMb} MiB":
        Cpu>=.96?"Prozessor ausgelastet":
        ep.Profile==InferenceProfile.Cpu?"":
        VideoMb>=ep.VideoLimitMb?$"Grafikspeicher des Spiels über {ep.VideoLimitMb} MiB":
        Graphics>=.93?"Grafikkarte ausgelastet":"";
    public int Budget(ModelEndpoint ep,ModelTier level){
        if(Limit(ep)!="")return 0;
        int tokens=level switch{ModelTier.Small=>320,ModelTier.Balanced=>512,_=>768};
        if(Cpu>.75||SpareMb<ep.ReserveMb*2||Graphics>.75||VideoMb>ep.VideoLimitMb*.8)tokens=Math.Min(tokens,320);
        return tokens;
    }
}
public enum ReplyKind { Native, Local, Cached, Inactive, Budget, Busy, TimedOut, Error, Invalid, Stale }
public sealed record MindAnswer(long Ticket,string Choice,string Tone,ReplyKind Kind)
{
    public bool FromModel=>Kind is ReplyKind.Local or ReplyKind.Cached;
    public string Status=>Kind switch{
        ReplyKind.Local=>"Lokales Modell · geprüft",ReplyKind.Cached=>"Geprüfte lokale Antwort erneut verwendet",
        ReplyKind.Budget=>(Reason==""?"Rechenbudget erreicht":Reason)+" · klassische Auswertung",
        ReplyKind.TimedOut=>"Zeitlimit · klassische Auswertung",ReplyKind.Busy=>"Warteschlange voll · klassische Auswertung",
        ReplyKind.Error=>"Lokaler Dienst nicht erreichbar · klassische Auswertung",
        ReplyKind.Invalid=>"Antwort unzulässig · klassische Auswertung",ReplyKind.Stale=>"Angebot abgelaufen · bitte neu anfragen",
        ReplyKind.Inactive=>"Modell aus · klassische Auswertung",_=>"Klassische Auswertung"};
    // Which limit of the device kept the request from the model.
    public string Reason {get;init;}="";
    internal Guid Session {get;init;}
    internal string State {get;init;}="";
    internal string Canonical {get;init;}="";
}
public sealed record ModelQuery(string Context,string[] Ids,int Tokens,int Priority,ModelEndpoint Device)
{
    internal string Action {get;init;}="";
    internal string Brief {get;init;}="";
}
public interface ILocalInference
{
    Task<string> Complete(ModelQuery request,CancellationToken cancellation);
}
public sealed class LoopbackChat : ILocalInference
{
    const int Limit=16*1024;
    static readonly HttpClient http=new(new HttpClientHandler{AllowAutoRedirect=false,UseProxy=false,UseCookies=false}){
        Timeout=Timeout.InfiniteTimeSpan,MaxResponseContentBufferSize=Limit
    };
    // The schema permits line breaks and indentation, and models use them unless asked not to.
    // Every token of the answer costs about half a second on a 12B model without a graphics card.
    static string Instruction(string action,string brief){
        const string output=" Wähle genau einen Schlüssel aus choices. Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone.";
        if(brief!="")return brief+output;
        return action switch{
            "botany.bed"=>"Berate am Beet passend zur Frage. Prüfe Standort, Feuchte und letzte Pflege. Bei Nässe kein Wasser. Ändere keine Mengen."+output,
            "creative.seat"=>"Wähle die passendste geprüfte Sitzplatzvorschau nach Wunsch, Schatten, Preis, Material und Weg."+output,
            "priority.morning"=>"Welcher erste Schritt passt zur Priorität? Beachte Fristen, Verderb, Trockenheit, Wetter und Wege."+output,
            _=>"Wähle genau eine erlaubte Option passend zum Ziel. Bei market.counter vertrittst du den Haushalt und schonst dessen Budget. Bei botany.route beachte Trockenheit und Wegzeit. Bei dynamics.outing beachte Wetter und Abwechslung. Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone."
        };
    }
    public async Task<string> Complete(ModelQuery q,CancellationToken token){
        if(!q.Device.Enabled||!q.Device.Valid()||OperatingSystem.IsBrowser())throw new InvalidOperationException();
        var url=new Uri($"http://127.0.0.1:{q.Device.Port}/v1/chat/completions");
        var schema=new { type="object",properties=new {
            choice=new {type="string",@enum=q.Ids},
            tone=new {type="string",@enum=new[]{"warm","direct","careful"}}},
            required=new[]{"choice","tone"},additionalProperties=false };
        var payload=new{
            model=q.Device.Name,stream=false,temperature=0,max_tokens=Math.Clamp(q.Tokens/8,40,96),
            messages=new[]{
                new {role="system",content=Instruction(q.Action,q.Brief)},
                new {role="user",content=q.Context}},
            chat_template_kwargs=new {enable_thinking=false},
            response_format=new{type="json_schema",json_schema=new{name="bloom_choice",strict=true,schema}}};
        using var req=new HttpRequestMessage(HttpMethod.Post,url){Content=new StringContent(JsonSerializer.Serialize(payload),Encoding.UTF8,"application/json")};
        using var response=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if(response.Content.Headers.ContentLength>Limit)throw new InvalidDataException();
        using var body=await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
        var buffer=new byte[Limit+1];int size=0;
        while(size<=Limit){
            int count=await body.ReadAsync(buffer.AsMemory(size),token).ConfigureAwait(false);
            if(count==0)break;
            size+=count;
        }
        if(size>Limit)throw new InvalidDataException();
        using var doc=JsonDocument.Parse(buffer.AsMemory(0,size),new(){MaxDepth=12});
        static JsonElement Object(JsonElement entry){
            if(entry.ValueKind!=JsonValueKind.Object)throw new InvalidDataException();
            var fields=new HashSet<string>();
            foreach(var field in entry.EnumerateObject())if(!fields.Add(field.Name))throw new InvalidDataException();
            return entry;
        }
        var list=Object(doc.RootElement).GetProperty("choices");
        if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength()!=1)throw new InvalidDataException();
        var item=Object(list[0]);
        if(item.TryGetProperty("finish_reason",out var finish)&&
            (finish.ValueKind!=JsonValueKind.String||finish.GetString() is not ("stop" or "tool_calls")))
            throw new InvalidDataException();
        var message=Object(item.GetProperty("message"));
        if(message.TryGetProperty("role",out var role)&&
            (role.ValueKind!=JsonValueKind.String||role.GetString()!="assistant"))throw new InvalidDataException();
        if(message.TryGetProperty("refusal",out var refusal)&&refusal.ValueKind!=JsonValueKind.Null)
            throw new InvalidDataException();
        if(message.TryGetProperty("tool_calls",out var calls)&&calls.ValueKind!=JsonValueKind.Null){
            if(calls.ValueKind!=JsonValueKind.Array||calls.GetArrayLength()!=1||
                message.TryGetProperty("content",out var other)&&other.ValueKind!=JsonValueKind.Null&&
                (other.ValueKind!=JsonValueKind.String||!string.IsNullOrWhiteSpace(other.GetString())))throw new InvalidDataException();
            var fn=Object(Object(calls[0]).GetProperty("function"));
            if(fn.GetProperty("name").GetString()!="bloom_choice")throw new InvalidDataException();
            return fn.GetProperty("arguments").GetString()??"";
        }
        if(finish.ValueKind==JsonValueKind.String&&finish.GetString()=="tool_calls")throw new InvalidDataException();
        return message.GetProperty("content").GetString()??"";
    }
}

// Only bounded immutable data enters the service. The queue, shared client and one worker
// outlive a menu. The cache key includes a non-persisted world nonce and the actor.
public sealed class MindService
{
    public const int Capacity=16;
    readonly ILocalInference provider;
    readonly object gate=new();
    readonly PriorityQueue<Work,(int,long)> pending=new();
    readonly Dictionary<string,(long At,string Choice,string Tone)> cache=[];
    bool running;
    long sequence;
    public int Waiting {get{lock(gate)return pending.Count;}}
    public static MindService Shared {get;}=new(new LoopbackChat());
    public MindService(ILocalInference client)=>provider=client;
    sealed record Work(ModelQuery Request,string Key,MindAnswer Native,CancellationToken Cancellation,
        TaskCompletionSource<MindAnswer> Completion,long Started);
    static MindAnswer Local(MindAnswer fallback,string id,string tone,ReplyKind kind)=>fallback with{
        Choice=id,Tone=tone,Kind=kind,Canonical=id+"/"+tone};
    internal Task<MindAnswer> Enqueue(ModelQuery q,Guid session,int actor,MindAnswer native,CancellationToken token){
        var raw=Encoding.UTF8.GetBytes($"{session}/{actor}/{native.State}/{q.Device}/{q.Tokens}/{q.Context}");
        string key=Convert.ToHexString(SHA256.HashData(raw));
        lock(gate){
            if(cache.TryGetValue(key,out var hit)&&Stopwatch.GetElapsedTime(hit.At).TotalSeconds<40&&q.Ids.Contains(hit.Choice))
                return Task.FromResult(Local(native,hit.Choice,hit.Tone,ReplyKind.Cached));
            if(pending.Count>=Capacity)return Task.FromResult(native with{Kind=ReplyKind.Busy});
            TaskCompletionSource<MindAnswer> completion=new(TaskCreationOptions.RunContinuationsAsynchronously);
            pending.Enqueue(new(q,key,native,token,completion,Stopwatch.GetTimestamp()),(-q.Priority,sequence++));
            if(!running){running=true;_ = Task.Run(Serve);}
            return completion.Task;
        }
    }
    async Task Serve(){
        while(true){
            Work work;
            lock(gate){
                if(pending.Count==0){running=false;return;}
                work=pending.Dequeue();
            }
            var result=work.Native;
            try{
                var remaining=TimeSpan.FromSeconds(work.Request.Device.Seconds)-Stopwatch.GetElapsedTime(work.Started);
                if(remaining<=TimeSpan.Zero||work.Cancellation.IsCancellationRequested)throw new OperationCanceledException();
                using var limit=CancellationTokenSource.CreateLinkedTokenSource(work.Cancellation);
                limit.CancelAfter(remaining);
                var text=await provider.Complete(work.Request,limit.Token).WaitAsync(limit.Token).ConfigureAwait(false);
                limit.Token.ThrowIfCancellationRequested();
                if(TryDecode(text,work.Request.Ids,out var id,out var tone)){
                    result=Local(result,id,tone,ReplyKind.Local);
                    lock(gate){
                        if(cache.Count>=128)cache.Remove(cache.MinBy(x=>x.Value.At).Key);
                        cache[work.Key]=(Stopwatch.GetTimestamp(),id,tone);
                    }
                }else result=result with{Kind=ReplyKind.Invalid};
            }catch(OperationCanceledException){result=result with{Kind=ReplyKind.TimedOut};}
            catch(Exception e) when(e is not OutOfMemoryException){
                result=result with{Kind=e is JsonException or InvalidDataException or KeyNotFoundException?ReplyKind.Invalid:ReplyKind.Error};
            }
            work.Completion.TrySetResult(result);
        }
    }
    internal static bool TryDecode(string text,string[] allowed,out string choice,out string tone){
        choice=tone="";
        if(text is not {Length:>0 and <=384})return false;
        try{
            using var doc=JsonDocument.Parse(text,new(){MaxDepth=3});
            var root=doc.RootElement;
            if(root.ValueKind!=JsonValueKind.Object||root.EnumerateObject().Count()!=2||
               !root.TryGetProperty("choice",out var c)||c.ValueKind!=JsonValueKind.String||
               !root.TryGetProperty("tone",out var t)||t.ValueKind!=JsonValueKind.String)return false;
            choice=c.GetString()!;tone=t.GetString()!;
            return allowed.Contains(choice)&&tone is "warm" or "direct" or "careful";
        }catch(JsonException){return false;}
    }
}
