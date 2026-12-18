using Godot;  // ↳ Importiert Godot
using System.Security.Cryptography;  // ↳ Importiert System.Security.Cryptography
using System.Text.Json;  // ↳ Importiert System.Text.Json
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class Main  // ↳ Definiert die Klasse Main
{  // ↳ Beginn von Main
    // Same market, same simulation interval, same camera position looking either
    // towards the market or away. The engine's counters include shadows and HUD.
    IEnumerable<int> MarketProfile(){  // ↳ Definiert MarketProfile mit Rückgabetyp IEnumerable<int>
        if(!Testing||!profiling)throw new InvalidOperationException("Nur im Messmodus.");  // ↳ Lehnt die Eingabe mit InvalidOperationException ab, falls !Testing||!profiling
        var seed=Valley.Create(263);  // ↳ Initialisiert seed mit Valley.Create(263)
        seed.Advance(3600);  // ↳ Rückt die Simulation um 3600 vor
        var start=ValleyStore.Encode(seed);  // ↳ Initialisiert start mit ValleyStore.Encode(seed)
        string? reference=null;  // ↳ Initialisiert reference mit null
        foreach(int distance in new[]{13,31,53}){  // ↳ Verarbeitet jedes distance aus new[]{13,31,53}
            foreach(bool facing in new[]{true,false}){  // ↳ Verarbeitet jedes facing aus new[]{true,false}
                LoadWorld(ValleyStore.Decode(start));  // ↳ Ruft LoadWorld auf
                var aim=WorldView.Locate(V.Market);  // ↳ Initialisiert aim mit WorldView.Locate(V.Market)
                float yaw=MathF.Atan2(-aim.X,-aim.Z);  // ↳ Initialisiert yaw mit MathF.Atan2(-aim.X,-aim.Z)
                World.Focus(aim,distance);World.Yaw=yaw;World.Pitch=.54f;  // ↳ Ruft World.Focus auf
                World.Camera(V,0,true);  // ↳ Ruft World.Camera auf
                var cam=World.Eye;  // ↳ Initialisiert cam mit World.Eye
                var fixedView=cam.GlobalTransform;  // ↳ Initialisiert fixedView mit cam.GlobalTransform
                if(!facing)fixedView.Basis=new Basis(Vector3.Up,MathF.PI)*fixedView.Basis;  // ↳ Setzt fixedView.Basis auf new Basis(Vector3.Up,MathF.PI)*fixedView…, falls !facing
                marketView=fixedView;  // ↳ Setzt marketView auf fixedView
                for(int i=0;i<8;i++)yield return 0;  // ↳ Wiederholt den Schritt, solange i<8
                bool inView=cam.IsPositionInFrustum(aim+Vector3.Up*1.1f);  // ↳ Initialisiert inView mit cam.IsPositionInFrustum(aim+Vector3.Up*1…
                Must(inView==facing,"Markt im Kamerakegel");  // ↳ Prüft „Markt im Kamerakegel“
                var durations=new double[40];  // ↳ Initialisiert durations mit new double[40]
                var draws=new long[durations.Length];var shapes=new long[durations.Length];  // ↳ Initialisiert draws mit new long[durations.Length]
                for(int i=0;i<durations.Length;i++){  // ↳ Wiederholt den Schritt, solange i<durations.Length
                    var t=Time.GetTicksUsec();  // ↳ Initialisiert t mit Time.GetTicksUsec()
                    V.Advance(.05);  // ↳ Rückt die Simulation um .05 vor
                    yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
                    durations[i]=(Time.GetTicksUsec()-t)/1000d;  // ↳ Setzt durations[i] auf (Time.GetTicksUsec()-t)/1000d
                    draws[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);  // ↳ Setzt draws[i] auf (long)RenderingServer.GetRenderingInfo…
                    shapes[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);  // ↳ Setzt shapes[i] auf (long)RenderingServer.GetRenderingInfo…
                }  // ↳ Ende von Zählschleife
                string digest=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(V)));  // ↳ Initialisiert digest mit Convert.ToHexString(SHA256.HashData…
                reference??=digest;  // ↳ Setzt reference nur dann auf digest, wenn der Wert fehlt
                Must(reference==digest,"Kamera verändert Spielstand");  // ↳ Prüft „Kamera verändert Spielstand“
                var row=new {seed=263,distance,eyeMetres=cam.GlobalPosition.DistanceTo(aim),inView,  // ↳ Initialisiert row mit new {seed=263,distance,eyeMetres=cam…
                    renderer=RenderingServer.GetVideoAdapterName(),saveSha256=digest,frameMs=durations.Average(),  // ↳ Ergänzt den Wert für row
                    fps=1000/durations.Average(),drawCalls=draws.Average(),primitives=shapes.Average(),durations,draws,shapes};  // ↳ Ergänzt den Wert für row
                string label=facing?"Markt":"Gegenblick";  // ↳ Initialisiert label mit je nach facing entweder "Markt" oder "Gegenblick"
                System.IO.File.WriteAllText(System.IO.Path.Combine(QaDir,$"Ort-{distance}-{label}.json"),JsonSerializer.Serialize(row));  // ↳ Ruft System.IO.File.WriteAllText auf
                GD.Print($"OK Ortsmessung · {label} · {distance} m · {row.drawCalls:F0} Aufrufe · {row.primitives:F0} Primitive · {row.frameMs:F2} ms");  // ↳ Gibt $"OK Ortsmessung · {label} ·… aus
                marketView=null;  // ↳ Setzt marketView auf null
            }  // ↳ Ende von Schleife über new[]{true,false}
        }  // ↳ Ende von Schleife über new[]{13,31,53}
        yield return 0;  // ↳ Gibt 0 als nächsten Wert aus
    }  // ↳ Ende von MarketProfile
    Transform3D? marketView;  // ↳ Legt marketView vom Typ Transform3D? an
}  // ↳ Ende von Main
