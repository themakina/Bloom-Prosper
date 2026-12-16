using Godot;

namespace Tal;

// Site history travels with the building, surface deposits belong to the
// ground. One shared texture serves the whole map, including batched paths.
internal sealed class SurfaceHistory
{
    const int Span=72;
    static ImageTexture? map;
    readonly byte[] values=new byte[4*Span*Span];
    WayMap? roads;
    int day,hour,revision=-1;
    public static ImageTexture Layer()
    {
        if(map!=null)return map;
        using var empty=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        empty.Fill(Colors.Transparent);
        return map=ImageTexture.CreateFromImage(empty);
    }
    internal static Color Trace(Valley v,Site b){
        float age=Math.Clamp(b.StandingDays(v.F.Day)/(float)(v.F.Options.Length*16),0,1);
        // Existing village buildings predate the first playable morning.
        if(b.Owner!=0)age=.38f+.62f*age;
        var patch=v.FloraAt(b.At);
        var access=v.FloraAt(b.Door);
        float contact=Math.Max(Math.Max(patch.Tracks,access.Tracks),Math.Max(patch.Compaction,access.Compaction)) / 255f;
        float growth=Math.Max(patch.Moss,access.Moss)/255f;
        float use=age;
        if(b.Kind=="pump"&&b.Owner==0){
            var water=v.S.Water;
            use=(float)Math.Clamp((water.Pumped-water.Settings().ServicedAt)/StationProgram.Interval,0,1);
        }
        return new(MathF.Sqrt(age),contact,growth,use);
    }
    public void Observe(Valley v)
    {
        int now=(int)v.F.Minutes/60;
        if(roads==v.Map&&day==v.F.Day&&(revision==v.GroundRevision||hour==now)&&pump==v.S.Water.Pumped&&
            serviced==(v.S.Water.Program?.ServicedAt??0))return;
        roads=v.Map;day=v.F.Day;hour=now;revision=v.GroundRevision;
        pump=v.S.Water.Pumped;serviced=v.S.Water.Program?.ServicedAt??0;
        Array.Clear(values);
        foreach(var b in v.S.Sites){
            var state=Trace(v,b);
            foreach(var p in b.Cells()){
                if(!p.Inside)continue;
                int k=4*((p.Z+36)*Span+p.X+36);
                values[k]=(byte)state.R8;values[k+1]=(byte)state.G8;
                values[k+2]=(byte)state.B8;values[k+3]=(byte)state.A8;
            }
        }
        using var update=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,values);
        Layer().Update(update);
    }
    decimal pump,serviced;

    public const string Coat=BloomAtmosphere.Code+"""
        uniform sampler2D history_map : filter_nearest, repeat_disable;
        varying flat vec4 history;
        vec4 finish_at(vec2 p){
            if(max(abs(p.x),abs(p.y))>=36.)return vec4(.53,.46,.02,.28);
            return textureLod(history_map,(p+vec2(36.001))/72.,0.);
        }
        """;
    public static void Bind(ShaderMaterial finish){
        finish.SetShaderParameter("history_map",Layer());
        BloomAtmosphere.Bind(finish);
    }
}
