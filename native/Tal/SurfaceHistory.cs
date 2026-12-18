using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Site history travels with the building, surface deposits belong to the
// ground. One shared texture serves the whole map, including batched paths.
internal sealed class SurfaceHistory  // ↳ Definiert die Klasse SurfaceHistory
{  // ↳ Beginn von SurfaceHistory
    const int Span=72;  // ↳ Initialisiert Span mit 72
    static ImageTexture? map;  // ↳ Legt map vom Typ ImageTexture? an
    readonly byte[] values=new byte[4*Span*Span];  // ↳ Initialisiert values mit new byte[4*Span*Span]
    WayMap? roads;  // ↳ Legt roads vom Typ WayMap? an
    int day,hour,revision=-1;  // ↳ Legt day, hour, revision vom Typ int an
    public static ImageTexture Layer()  // ↳ Definiert Layer mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Layer
        if(map!=null)return map;  // ↳ Liefert map, falls map!=null
        using var empty=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert empty mit Image.CreateEmpty(Span,Span,false,Image…
        empty.Fill(Colors.Transparent);  // ↳ Ruft empty.Fill mit Colors.Transparent auf
        return map=ImageTexture.CreateFromImage(empty);  // ↳ Liefert map=ImageTexture.CreateFromImage(empty)
    }  // ↳ Ende von Layer
    internal static Color Trace(Valley v,Site b){  // ↳ Definiert Trace mit Rückgabetyp Color
        float age=Math.Clamp(b.StandingDays(v.F.Day)/(float)(v.F.Options.Length*16),0,1);  // ↳ Initialisiert age mit den begrenzten Wert aus (b.StandingDays(v.F.Day)/(float)(v.F…
        // Existing village buildings predate the first playable morning.
        if(b.Owner!=0)age=.38f+.62f*age;  // ↳ Setzt age auf .38f+.62f*age, falls b.Owner!=0
        var patch=v.FloraAt(b.At);  // ↳ Initialisiert patch mit v.FloraAt(b.At)
        var access=v.FloraAt(b.Door);  // ↳ Initialisiert access mit v.FloraAt(b.Door)
        float contact=Math.Max(Math.Max(patch.Tracks,access.Tracks),Math.Max(patch.Compaction,access.Compaction)) / 255f;  // ↳ Initialisiert contact mit Math.Max(Math.Max(patch.Tracks,access…
        float growth=Math.Max(patch.Moss,access.Moss)/255f;  // ↳ Initialisiert growth mit Math.Max(patch.Moss,access.Moss)/255f
        float use=age;  // ↳ Initialisiert use mit age
        if(b.Kind=="pump"&&b.Owner==0){  // ↳ Führt den Zweig aus, wenn b.Kind=="pump"&&b.Owner==0
            var water=v.S.Water;  // ↳ Initialisiert water mit v.S.Water
            use=(float)Math.Clamp((water.Pumped-water.Settings().ServicedAt)/StationProgram.Interval,0,1);  // ↳ Setzt use auf (float)Math.Clamp((water.Pumped-water…
        }  // ↳ Ende von Bedingung b.Kind=="pump"&&b.Owner==0
        return new(MathF.Sqrt(age),contact,growth,use);  // ↳ Liefert eine neue Instanz mit (MathF.Sqrt(age),contact,growth,use)
    }  // ↳ Ende von Trace
    public void Observe(Valley v)  // ↳ Definiert die Aktion Observe
    {  // ↳ Beginn von Observe
        int now=(int)v.F.Minutes/60;  // ↳ Initialisiert now mit (int)v.F.Minutes/60
        if(roads==v.Map&&day==v.F.Day&&(revision==v.GroundRevision||hour==now)&&pump==v.S.Water.Pumped&&  // ↳ Beendet den Aufruf, falls roads==v.Map&&day==v.F.Day&&(revision==v…
            serviced==(v.S.Water.Program?.ServicedAt??0))return;  // ↳ Verknüpft die Teilausdrücke mit ==
        roads=v.Map;day=v.F.Day;hour=now;revision=v.GroundRevision;  // ↳ Setzt roads auf v.Map
        pump=v.S.Water.Pumped;serviced=v.S.Water.Program?.ServicedAt??0;  // ↳ Setzt pump auf v.S.Water.Pumped
        Array.Clear(values);  // ↳ Leert Array
        foreach(var b in v.S.Sites){  // ↳ Verarbeitet jedes b aus v.S.Sites
            var state=Trace(v,b);  // ↳ Initialisiert state mit Trace(v,b)
            foreach(var p in b.Cells()){  // ↳ Verarbeitet jedes p aus b.Cells()
                if(!p.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !p.Inside
                int k=4*((p.Z+36)*Span+p.X+36);  // ↳ Initialisiert k mit 4*((p.Z+36)*Span+p.X+36)
                values[k]=(byte)state.R8;values[k+1]=(byte)state.G8;  // ↳ Setzt values[k] auf (byte)state.R8
                values[k+2]=(byte)state.B8;values[k+3]=(byte)state.A8;  // ↳ Setzt values[k+2] auf (byte)state.B8
            }  // ↳ Ende von Schleife über b.Cells()
        }  // ↳ Ende von Schleife über v.S.Sites
        using var update=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,values);  // ↳ Initialisiert update mit Image.CreateFromData(Span,Span,false,Image…
        Layer().Update(update);  // ↳ Ruft Layer().Update mit update auf
    }  // ↳ Ende von Observe
    decimal pump,serviced;  // ↳ Legt pump, serviced vom Typ decimal an

    public const string Coat=BloomAtmosphere.Code+"""
        uniform sampler2D history_map : filter_nearest, repeat_disable;
        varying flat vec4 history;
        vec4 finish_at(vec2 p){
            if(max(abs(p.x),abs(p.y))>=36.)return vec4(.53,.46,.02,.28);
            return textureLod(history_map,(p+vec2(36.001))/72.,0.);
        }
        """;  // ↳ Ergänzt das Feld Coat
    public static void Bind(ShaderMaterial finish){  // ↳ Definiert die Aktion Bind
        finish.SetShaderParameter("history_map",Layer());  // ↳ Ruft finish.SetShaderParameter auf
        BloomAtmosphere.Bind(finish);  // ↳ Ruft BloomAtmosphere.Bind mit finish auf
    }  // ↳ Ende von Bind
}  // ↳ Ende von SurfaceHistory
