using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Tal;
using static GardenAdviceTests;

// A disposable HTTP peer, bound to an OS-assigned loopback port. No inference,
// user configuration, model file, log of requests or outbound access.
static class GardenLoopback
{
    static async Task<string> Request(NetworkStream pipe,CancellationToken cancel)
    {
        byte[] data=new byte[16384];
        int length=0,start=0,size=0;
        while(length<data.Length){
            int count=await pipe.ReadAsync(data.AsMemory(length),cancel);
            if(count==0)break;
            length+=count;
            if(start==0){
                string head=Encoding.ASCII.GetString(data,0,length);
                int marker=head.IndexOf("\r\n\r\n",StringComparison.Ordinal);
                if(marker<0)continue;
                start=marker+4;
                string[] fields=head[..marker].Split("\r\n");
                Check(fields[0]=="POST /v1/chat/completions HTTP/1.1","Lokaler Pfad");
                size=int.Parse(fields.Single(x=>x.StartsWith("Content-Length:",StringComparison.OrdinalIgnoreCase)).Split(':')[1]);
                Check(size>0&&size<=data.Length-start,"Begrenzte Nachricht");
            }
            if(length>=start+size)return Encoding.UTF8.GetString(data,start,size);
        }
        throw new InvalidDataException("Lokale Anfrage unvollständig.");
    }

    internal static async Task Probe(Valley v,BloomTicket ticket,string instruction,string evidence,string mode="ok"){
        using var listener=new TcpListener(IPAddress.Loopback,0);
        listener.Start(1);
        int port=((IPEndPoint)listener.LocalEndpoint).Port;
        var ep=new ModelEndpoint(true,port,"test/garten",Seconds:3);
        using var deadline=new CancellationTokenSource(4500);
        using var source=new CancellationTokenSource();
        var load=new MachineLoad(.81,4096,250,.1); // active 320-token profile
        var send=v.Brain.AskLocal(ticket,ep,load,source.Token,new MindService(new LoopbackChat()));
        var connect=listener.AcceptTcpClientAsync(deadline.Token).AsTask();
        if(await Task.WhenAny(send,connect)==send)
            throw new InvalidOperationException("Lokale Anfrage vor Übertragung beendet "+ticket.Spec.Id+" "+(await send).Kind);
        using var peer=await connect;
        using var stream=peer.GetStream();
        using var request=JsonDocument.Parse(await Request(stream,deadline.Token));
        var root=request.RootElement;
        var entries=root.GetProperty("messages");
        string system=entries[0].GetProperty("content").GetString()!;
        string body=entries[1].GetProperty("content").GetString()!;
        int bytes=Encoding.UTF8.GetByteCount(body);
        Check(entries.GetArrayLength()==2&&system.Contains(instruction)&&system.EndsWith("Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone.",StringComparison.Ordinal)&&
            root.GetProperty("max_tokens").GetInt32()==40&&
            !root.GetProperty("stream").GetBoolean()&&bytes<=640,"Ziel und kleines Budget "+ticket.Spec.Id);
        using var context=JsonDocument.Parse(body);
        var facts=context.RootElement;
        var keys=ticket.State.Options.Select(x=>x.Id).ToArray();
        var schema=root.GetProperty("response_format").GetProperty("json_schema").GetProperty("schema");
        Check(facts.GetProperty("action").GetString()==ticket.Spec.Id&&facts.GetProperty("facts").GetString()!.Contains(evidence)&&
            facts.EnumerateObject().Count()==3&&
            facts.GetProperty("choices").EnumerateObject().Select(x=>x.Name).SequenceEqual(keys)&&
            schema.GetProperty("properties").GetProperty("choice").GetProperty("enum").EnumerateArray().Select(x=>x.GetString()).SequenceEqual(keys),
            "Nur freigegebene Fakten und Optionen "+ticket.Spec.Id);
        foreach(var option in ticket.State.Options){
            string detail=facts.GetProperty("choices").GetProperty(option.Id).GetString()!;
            Check(detail.Contains(option.Label)&&(ticket.Spec.Id!="creative.seat"||
                detail.Contains("€")&&detail.Contains("Weg")),"Auswahl mit Preis, Material und Weg");
        }
        var answer=JsonSerializer.Serialize(new{choice=keys[^1],tone="careful"});
        string output=JsonSerializer.Serialize(new{choices=new[]{new{
            finish_reason=mode=="cut"?"length":"stop",message=new{role="assistant",content=answer}}}});
        if(mode=="duplicate")output=output.Replace("\"message\":","\"message\":{},\"message\":");
        bool redirect=mode=="redirect";
        string status=redirect?$"307 Temporary Redirect\r\nLocation: http://127.0.0.1:{port}/anderer-pfad":"200 OK";
        if(mode=="cancel")source.Cancel();
        else{
            string packet=$"HTTP/1.1 {status}\r\nConnection: close\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(output)}\r\n\r\n{output}";
            await stream.WriteAsync(Encoding.UTF8.GetBytes(packet),deadline.Token);
        }
        var result=await send.WaitAsync(deadline.Token);
        var expected=mode switch{"ok"=>ReplyKind.Local,"redirect"=>ReplyKind.Error,"cancel"=>ReplyKind.TimedOut,_=>ReplyKind.Invalid};
        Check(result.Kind==expected&&!listener.Pending()&&v.Brain.ApplyAnswer(ticket,result).Ok&&!v.Busy&&
            result.Choice==(mode=="ok"?keys[^1]:ticket.State.Native),"HTTP "+mode+" / "+result.Kind);
        if(mode=="ok")Console.WriteLine($"OK LOKALDIENST · {ticket.Spec.Id} · {bytes}/640 Byte, {keys.Length} Wahlmöglichkeiten, lokaler HTTP-Prüfdienst ohne Modell");
    }
}
