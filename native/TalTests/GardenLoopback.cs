using System.Net;  // ↳ Importiert System.Net
using System.Net.Sockets;  // ↳ Importiert System.Net.Sockets
using System.Text;  // ↳ Importiert System.Text
using System.Text.Json;  // ↳ Importiert System.Text.Json
using Tal;  // ↳ Importiert Tal
using static GardenAdviceTests;  // ↳ Importiert GardenAdviceTests

// A disposable HTTP peer, bound to an OS-assigned loopback port. No inference,
// user configuration, model file, log of requests or outbound access.
static class GardenLoopback  // ↳ Definiert die Klasse GardenLoopback
{  // ↳ Beginn von GardenLoopback
    static async Task<string> Request(NetworkStream pipe,CancellationToken cancel)  // ↳ Definiert Request mit Rückgabetyp Task<string>
    {  // ↳ Beginn von Request
        byte[] data=new byte[16384];  // ↳ Initialisiert data mit new byte[16384]
        int length=0,start=0,size=0;  // ↳ Legt length, start, size vom Typ int an
        while(length<data.Length){  // ↳ Wiederholt den Block, solange length<data.Length
            int count=await pipe.ReadAsync(data.AsMemory(length),cancel);  // ↳ Initialisiert count mit await pipe.ReadAsync(data.AsMemory(length)…
            if(count==0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls count==0
            length+=count;  // ↳ Ergänzt length um count
            if(start==0){  // ↳ Führt den Zweig aus, wenn start==0
                string head=Encoding.ASCII.GetString(data,0,length);  // ↳ Initialisiert head mit Encoding.ASCII.GetString(data,0,length)
                int marker=head.IndexOf("\r\n\r\n",StringComparison.Ordinal);  // ↳ Initialisiert marker mit head.IndexOf("\r\n\r\n",StringComparison…
                if(marker<0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls marker<0
                start=marker+4;  // ↳ Setzt start auf marker+4
                string[] fields=head[..marker].Split("\r\n");  // ↳ Initialisiert fields mit head[..marker].Split("\r\n")
                Check(fields[0]=="POST /v1/chat/completions HTTP/1.1","Lokaler Pfad");  // ↳ Prüft „Lokaler Pfad“
                size=int.Parse(fields.Single(x=>x.StartsWith("Content-Length:",StringComparison.OrdinalIgnoreCase)).Split(':')[1]);  // ↳ Setzt size auf int.Parse(fields.Single(x=>x.StartsWith…
                Check(size>0&&size<=data.Length-start,"Begrenzte Nachricht");  // ↳ Prüft „Begrenzte Nachricht“
            }  // ↳ Ende von Bedingung start==0
            if(length>=start+size)return Encoding.UTF8.GetString(data,start,size);  // ↳ Liefert Encoding.UTF8.GetString(data,start,size), falls length>=start+size
        }  // ↳ Ende von while-Schleife
        throw new InvalidDataException("Lokale Anfrage unvollständig.");  // ↳ Lehnt die Eingabe mit InvalidDataException ab
    }  // ↳ Ende von Request

    internal static async Task Probe(Valley v,BloomTicket ticket,string instruction,string evidence,string mode="ok"){  // ↳ Definiert Probe mit Rückgabetyp Task
        using var listener=new TcpListener(IPAddress.Loopback,0);  // ↳ Initialisiert listener mit ein neues Objekt vom Typ TcpListener
        listener.Start(1);  // ↳ Ruft listener.Start mit 1 auf
        int port=((IPEndPoint)listener.LocalEndpoint).Port;  // ↳ Initialisiert port mit ((IPEndPoint)listener.LocalEndpoint).Port
        var ep=new ModelEndpoint(true,port,"test/garten",Seconds:3);  // ↳ Initialisiert ep mit ein neues Objekt vom Typ ModelEndpoint
        using var deadline=new CancellationTokenSource(4500);  // ↳ Initialisiert deadline mit ein neues Objekt vom Typ CancellationTokenSource
        using var source=new CancellationTokenSource();  // ↳ Initialisiert source mit ein neues Objekt vom Typ CancellationTokenSource
        var load=new MachineLoad(.81,4096,250,.1); // active 320-token profile  // ↳ Initialisiert load mit ein neues Objekt vom Typ MachineLoad
        var send=v.Brain.AskLocal(ticket,ep,load,source.Token,new MindService(new LoopbackChat()));  // ↳ Initialisiert send mit v.Brain.AskLocal(ticket,ep,load,source…
        var connect=listener.AcceptTcpClientAsync(deadline.Token).AsTask();  // ↳ Initialisiert connect mit listener.AcceptTcpClientAsync(deadline…
        if(await Task.WhenAny(send,connect)==send)  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls await Task.WhenAny(send,connect)==send
            throw new InvalidOperationException("Lokale Anfrage vor Übertragung beendet "+ticket.Spec.Id+" "+(await send).Kind);  // ↳ Lehnt die Eingabe mit InvalidOperationException ab
        using var peer=await connect;  // ↳ Initialisiert peer mit await connect
        using var stream=peer.GetStream();  // ↳ Initialisiert stream mit peer.GetStream()
        using var request=JsonDocument.Parse(await Request(stream,deadline.Token));  // ↳ Initialisiert request mit JsonDocument.Parse(await Request(stream…
        var root=request.RootElement;  // ↳ Initialisiert root mit request.RootElement
        var entries=root.GetProperty("messages");  // ↳ Initialisiert entries mit root.GetProperty("messages")
        string system=entries[0].GetProperty("content").GetString()!;  // ↳ Initialisiert system mit entries[0].GetProperty("content")…
        string body=entries[1].GetProperty("content").GetString()!;  // ↳ Initialisiert body mit entries[1].GetProperty("content")…
        int bytes=Encoding.UTF8.GetByteCount(body);  // ↳ Initialisiert bytes mit Encoding.UTF8.GetByteCount(body)
        Check(entries.GetArrayLength()==2&&system.Contains(instruction)&&system.EndsWith("Antworte in einer Zeile ohne Leerzeichen, nur als JSON mit choice und tone.",StringComparison.Ordinal)&&  // ↳ Prüft entries.GetArrayLength()=…
            root.GetProperty("max_tokens").GetInt32()==40&&  // ↳ Verknüpft die Teilausdrücke mit ==
            !root.GetProperty("stream").GetBoolean()&&bytes<=640,"Ziel und kleines Budget "+ticket.Spec.Id);  // ↳ Ergänzt die Argumente von Check
        using var context=JsonDocument.Parse(body);  // ↳ Initialisiert context mit JsonDocument.Parse(body)
        var facts=context.RootElement;  // ↳ Initialisiert facts mit context.RootElement
        var keys=ticket.State.Options.Select(x=>x.Id).ToArray();  // ↳ Initialisiert keys mit ein Array aus ticket.State.Options.Select(x=>x.Id)
        var schema=root.GetProperty("response_format").GetProperty("json_schema").GetProperty("schema");  // ↳ Initialisiert schema mit root.GetProperty("response_format")…
        Check(facts.GetProperty("action").GetString()==ticket.Spec.Id&&facts.GetProperty("facts").GetString()!.Contains(evidence)&&  // ↳ Prüft facts.GetProperty("action")…
            facts.EnumerateObject().Count()==3&&  // ↳ Verknüpft die Teilausdrücke mit ==
            facts.GetProperty("choices").EnumerateObject().Select(x=>x.Name).SequenceEqual(keys)&&  // ↳ Ruft SequenceEqual mit keys auf
            schema.GetProperty("properties").GetProperty("choice").GetProperty("enum").EnumerateArray().Select(x=>x.GetString()).SequenceEqual(keys),  // ↳ Ruft SequenceEqual mit keys auf
            "Nur freigegebene Fakten und Optionen "+ticket.Spec.Id);  // ↳ Übergibt "Nur freigegebene Fakten und Optionen "…
        foreach(var option in ticket.State.Options){  // ↳ Verarbeitet jedes option aus ticket.State.Options
            string detail=facts.GetProperty("choices").GetProperty(option.Id).GetString()!;  // ↳ Initialisiert detail mit facts.GetProperty("choices").GetProperty…
            Check(detail.Contains(option.Label)&&(ticket.Spec.Id!="creative.seat"||  // ↳ Prüft „Auswahl mit Preis, Material und Weg“
                detail.Contains("€")&&detail.Contains("Weg")),"Auswahl mit Preis, Material und Weg");  // ↳ Verknüpft die Teilausdrücke mit &&
        }  // ↳ Ende von Schleife über ticket.State.Options
        var answer=JsonSerializer.Serialize(new{choice=keys[^1],tone="careful"});  // ↳ Initialisiert answer mit JsonSerializer.Serialize(new{choice=keys…
        string output=JsonSerializer.Serialize(new{choices=new[]{new{  // ↳ Initialisiert output mit JsonSerializer.Serialize(new{choices=new[…
            finish_reason=mode=="cut"?"length":"stop",message=new{role="assistant",content=answer}}}});  // ↳ Ergänzt die Argumente von JsonSerializer.Serialize
        if(mode=="duplicate")output=output.Replace("\"message\":","\"message\":{},\"message\":");  // ↳ Setzt output auf output.Replace("\"message\":"…, falls mode=="duplicate"
        bool redirect=mode=="redirect";  // ↳ Initialisiert redirect mit mode=="redirect"
        string status=redirect?$"307 Temporary Redirect\r\nLocation: http://127.0.0.1:{port}/anderer-pfad":"200 OK";  // ↳ Initialisiert status mit je nach redirect entweder $"307 Temporary… oder "200 OK"
        if(mode=="cancel")source.Cancel();  // ↳ Ruft source.Cancel auf, falls mode=="cancel"
        else{  // ↳ Führt den Alternativzweig aus
            string packet=$"HTTP/1.1 {status}\r\nConnection: close\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(output)}\r\n\r\n{output}";  // ↳ Initialisiert packet mit $"HTTP/1.1 {status}\r\nConnection:…
            await stream.WriteAsync(Encoding.UTF8.GetBytes(packet),deadline.Token);  // ↳ Setzt Probe fort
        }  // ↳ Ende von Alternativzweig
        var result=await send.WaitAsync(deadline.Token);  // ↳ Initialisiert result mit await send.WaitAsync(deadline.Token)
        var expected=mode switch{"ok"=>ReplyKind.Local,"redirect"=>ReplyKind.Error,"cancel"=>ReplyKind.Cancelled,_=>ReplyKind.Invalid};  // ↳ Prüft einen echten HTTP-Abbruch unabhängig von abgelaufenen Fristen
        Check(result.Kind==expected&&!listener.Pending()&&v.Brain.ApplyAnswer(ticket,result).Ok&&!v.Busy&&  // ↳ Prüft result.Kind==expected&&!listener…
            result.Choice==(mode=="ok"?keys[^1]:ticket.State.Native),"HTTP "+mode+" / "+result.Kind);  // ↳ Verknüpft die Teilausdrücke mit ==
        if(mode=="ok")Console.WriteLine($"OK LOKALDIENST · {ticket.Spec.Id} · {bytes}/640 Byte, {keys.Length} Wahlmöglichkeiten, lokaler HTTP-Prüfdienst ohne Modell");  // ↳ Gibt $"OK LOKALDIENST · {ticket.Spec… aus, falls mode=="ok"
    }  // ↳ Ende von Probe
}  // ↳ Ende von GardenLoopback
