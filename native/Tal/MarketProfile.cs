using Godot;
using System.Security.Cryptography;
using System.Text.Json;
namespace Tal;

public partial class Main
{
    // Same market, same simulation interval, same camera position looking either
    // towards the market or away. The engine's counters include shadows and HUD.
    IEnumerable<int> MarketProfile(){
        if(!Testing||!profiling)throw new InvalidOperationException("Nur im Messmodus.");
        var seed=Valley.Create(263);
        seed.Advance(3600);
        var start=ValleyStore.Encode(seed);
        string? reference=null;
        foreach(int distance in new[]{13,31,53}){
            foreach(bool facing in new[]{true,false}){
                LoadWorld(ValleyStore.Decode(start));
                var aim=WorldView.Locate(V.Market);
                float yaw=MathF.Atan2(-aim.X,-aim.Z);
                World.Focus(aim,distance);World.Yaw=yaw;World.Pitch=.54f;
                World.Camera(V,0,true);
                var cam=World.Eye;
                var fixedView=cam.GlobalTransform;
                if(!facing)fixedView.Basis=new Basis(Vector3.Up,MathF.PI)*fixedView.Basis;
                marketView=fixedView;
                for(int i=0;i<8;i++)yield return 0;
                bool inView=cam.IsPositionInFrustum(aim+Vector3.Up*1.1f);
                Must(inView==facing,"Markt im Kamerakegel");
                var durations=new double[40];
                var draws=new long[durations.Length];var shapes=new long[durations.Length];
                for(int i=0;i<durations.Length;i++){
                    var t=Time.GetTicksUsec();
                    V.Advance(.05);
                    yield return 0;
                    durations[i]=(Time.GetTicksUsec()-t)/1000d;
                    draws[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalDrawCallsInFrame);
                    shapes[i]=(long)RenderingServer.GetRenderingInfo(RenderingServer.RenderingInfo.TotalPrimitivesInFrame);
                }
                string digest=Convert.ToHexString(SHA256.HashData(ValleyStore.Encode(V)));
                reference??=digest;
                Must(reference==digest,"Kamera verändert Spielstand");
                var row=new {seed=263,distance,eyeMetres=cam.GlobalPosition.DistanceTo(aim),inView,
                    renderer=RenderingServer.GetVideoAdapterName(),saveSha256=digest,frameMs=durations.Average(),
                    fps=1000/durations.Average(),drawCalls=draws.Average(),primitives=shapes.Average(),durations,draws,shapes};
                string label=facing?"Markt":"Gegenblick";
                System.IO.File.WriteAllText(System.IO.Path.Combine(QaDir,$"Ort-{distance}-{label}.json"),JsonSerializer.Serialize(row));
                GD.Print($"OK Ortsmessung · {label} · {distance} m · {row.drawCalls:F0} Aufrufe · {row.primitives:F0} Primitive · {row.frameMs:F2} ms");
                marketView=null;
            }
        }
        yield return 0;
    }
    Transform3D? marketView;
}
