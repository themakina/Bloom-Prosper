using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Optional maps load as a complete family. A profile change can unload a
// family mid-request. Drain the completed operation without binding stale data.
internal sealed class MapFamily(params string[] paths)  // ↳ Definiert die Klasse MapFamily
{  // ↳ Beginn von MapFamily
    readonly Texture2D?[] maps=new Texture2D?[paths.Length];  // ↳ Initialisiert maps mit new Texture2D?[paths.Length]
    readonly bool[] pending=new bool[paths.Length];  // ↳ Initialisiert pending mit new bool[paths.Length]
    bool wanted,changedOnMain;  // ↳ Legt wanted, changedOnMain vom Typ bool an
    internal bool Pending=>Array.IndexOf(pending,true)>=0;  // ↳ Erfasst auch noch laufende Ladevorgänge abgewählter Stufen.
    public bool Ready=>wanted&&maps.All(t=>t!=null);  // ↳ Ready liefert wanted&&maps.All(t=>t!=null)
    public Texture2D this[int i]=>maps[i]!;  // ↳ Setzt MapFamily fort
    public void Request(bool enabled){  // ↳ Definiert die Aktion Request
        if(wanted==enabled)return;  // ↳ Beendet den Aufruf, falls wanted==enabled
        wanted=enabled;  // ↳ Setzt wanted auf enabled
        if(!enabled){Array.Clear(maps);return;}  // ↳ Führt den Zweig aus, wenn !enabled
        for(int i=0;i<paths.Length;i++){  // ↳ Wiederholt den Schritt, solange i<paths.Length
            if(pending[i])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls pending[i]
            // The verification renderer has no GPU upload queue. Concurrent
            // texture creation can race its dummy texture storage.
            if(DisplayServer.GetName()=="headless"){  // ↳ Führt den Zweig aus, wenn DisplayServer.GetName()=="headless"
                maps[i]=GD.Load<Texture2D>(paths[i]);  // ↳ Setzt maps[i] auf GD.Load<Texture2D>(paths[i])
                changedOnMain=true;  // ↳ Setzt changedOnMain auf true
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung DisplayServer.GetName()=…
            pending[i]=ResourceLoader.LoadThreadedRequest(paths[i],"Texture2D")==Error.Ok;  // ↳ Setzt pending[i] auf ResourceLoader.LoadThreadedRequest(paths[i…
            if(!pending[i])GD.PushWarning("Grundmaterial bleibt aktiv. Karte fehlt "+paths[i]);  // ↳ Ruft GD.PushWarning auf, falls !pending[i]
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Request
    public bool Poll(){  // ↳ Definiert Poll mit Rückgabetyp bool
        bool changed=changedOnMain;changedOnMain=false;  // ↳ Initialisiert changed mit changedOnMain
        for(int i=0;i<paths.Length;i++){  // ↳ Wiederholt den Schritt, solange i<paths.Length
            if(!pending[i])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !pending[i]
            var state=ResourceLoader.LoadThreadedGetStatus(paths[i]);  // ↳ Initialisiert state mit ResourceLoader.LoadThreadedGetStatus(paths…
            if(state==ResourceLoader.ThreadLoadStatus.InProgress)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls state==ResourceLoader.ThreadLoadStatus…
            pending[i]=false;  // ↳ Setzt pending[i] auf false
            if(state!=ResourceLoader.ThreadLoadStatus.Loaded){  // ↳ Führt den Zweig aus, wenn state!=ResourceLoader.ThreadLoadStatus…
                GD.PushWarning("Grundmaterial bleibt aktiv. Ladefehler "+paths[i]);  // ↳ Ruft GD.PushWarning auf
                continue;  // ↳ Wechselt zum nächsten Durchlauf
            }  // ↳ Ende von Bedingung state!=ResourceLoader…
            var texture=ResourceLoader.LoadThreadedGet(paths[i]) as Texture2D;  // ↳ Initialisiert texture mit ResourceLoader.LoadThreadedGet(paths[i])…
            if(wanted){maps[i]=texture;changed=true;}  // ↳ Führt den Zweig aus, wenn wanted
        }  // ↳ Ende von Zählschleife
        return changed;  // ↳ Liefert changed
    }  // ↳ Ende von Poll
}  // ↳ Ende von MapFamily

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    static readonly MapFamily daylightMaps=new(  // ↳ Initialisiert daylightMaps mit eine neue Instanz mit ( Haven.Select("Licht","Himmel").Panorama,…
        Haven.Select("Licht","Himmel").Panorama,  // ↳ Übergibt Haven.Select("Licht","Himmel").Panorama
        Haven.Select("Licht","Himmel","*","Wolken").Panorama,  // ↳ Übergibt Haven.Select("Licht","Himmel","*","Wolken"…
        Haven.Select("Licht","Himmel","*","Dämmerung").Panorama);  // ↳ Übergibt Haven.Select("Licht","Himmel","*"…
    static readonly string[] skies=["high_sun","grey_sky","low_sun"];  // ↳ Initialisiert skies mit ["high_sun","grey_sky","low_sun"]
    internal bool PanoramaActive {get;private set;}  // ↳ Definiert die Eigenschaft PanoramaActive vom Typ bool
    internal static bool PanoramaSupport=>RenderingServer.HasOsFeature("bptc");  // ↳ PanoramaSupport liefert RenderingServer.HasOsFeature("bptc")
    void PanoramaQuality(bool active){  // ↳ Definiert die Aktion PanoramaQuality
        daylightMaps.Request(active&&PanoramaSupport);  // ↳ Ruft daylightMaps.Request auf
        PollPanorama();  // ↳ Ruft PollPanorama auf
    }  // ↳ Ende von PanoramaQuality
    static readonly List<WeakReference<ShaderMaterial>> mirrors=[];  // ↳ Initialisiert mirrors mit []
    static bool reflected;  // ↳ Legt reflected vom Typ bool an
    static void BindSky(ShaderMaterial target,bool use){  // ↳ Definiert die Aktion BindSky
        for(int i=0;i<skies.Length;i++)  // ↳ Wiederholt den Schritt, solange i<skies.Length
            target.SetShaderParameter(skies[i],use?daylightMaps[i]:default(Variant));  // ↳ Ruft target.SetShaderParameter auf
        target.SetShaderParameter("panoramas",use);  // ↳ Ruft target.SetShaderParameter auf
    }  // ↳ Ende von BindSky
    internal static void MirrorSky(ShaderMaterial target){  // ↳ Definiert die Aktion MirrorSky
        mirrors.RemoveAll(w=>!w.TryGetTarget(out var old)||!GodotObject.IsInstanceValid(old));  // ↳ Ruft mirrors.RemoveAll auf
        mirrors.Add(new(target));  // ↳ Ergänzt new(target) in mirrors
        BindSky(target,daylightMaps.Ready);  // ↳ Ruft BindSky auf
    }  // ↳ Ende von MirrorSky
    void PollPanorama(){  // ↳ Definiert die Aktion PollPanorama
        daylightMaps.Poll();  // ↳ Ruft daylightMaps.Poll auf
        bool use=daylightMaps.Ready&&dome!=null;  // ↳ Initialisiert use mit daylightMaps.Ready&&dome!=null
        if(reflected!=use){  // ↳ Führt den Zweig aus, wenn reflected!=use
            reflected=use;  // ↳ Setzt reflected auf use
            foreach(var item in mirrors)  // ↳ Verarbeitet jedes item aus mirrors
                if(item.TryGetTarget(out var target)&&GodotObject.IsInstanceValid(target))BindSky(target,use);  // ↳ Ruft BindSky auf, falls item.TryGetTarget(out var target…
        }  // ↳ Ende von Bedingung reflected!=use
        if(use==PanoramaActive||dome==null)return;  // ↳ Beendet den Aufruf, falls use==PanoramaActive||dome==null
        BindSky(dome,use);  // ↳ Ruft BindSky auf
        PanoramaActive=use;  // ↳ Setzt PanoramaActive auf use
    }  // ↳ Ende von PollPanorama

    // UV peaks measured in the original RGBE panoramas. Align the captured
    // azimuth with the simulated sun, suppress the static solar disc and
    // leave the energy and direction of the hard shadow to the orbit.
    internal const string Panorama="""
        uniform sampler2D high_sun : filter_linear_mipmap,repeat_enable;
        uniform sampler2D grey_sky : filter_linear_mipmap,repeat_enable;
        uniform sampler2D low_sun : filter_linear_mipmap,repeat_enable;
        uniform bool panoramas=false;
        vec3 sky_exposure(vec3 hdr,float gain){
            vec3 c=hdr*gain;
            return pow(c/(1.+c),vec3(.45455));
        }
        vec3 read_dome(vec3 dir,vec3 sun,float weather,float gold){
            vec2 facing=normalize(sun.xz+vec2(.00003,.00001));
            float azimuth=atan(dot(dir.xz,vec2(facing.y,-facing.x)),dot(dir.xz,facing)+.000001)/6.2831853;
            float v=acos(clamp(dir.y,0.,1.))*.318309886;
            vec3 cloudy=sky_exposure(texture(grey_sky,vec2(azimuth+.582,v)).rgb,.46);
            vec3 noon=sky_exposure(texture(high_sun,vec2(azimuth+.594727,v)).rgb,1.19);
            vec3 early=sky_exposure(texture(low_sun,vec2(azimuth+.59961,v)).rgb,1.46);
            // Remove both photographed suns, including their outer glare.
            float x=azimuth*2.;
            noon=mix(.89*cloudy+.11,noon,smoothstep(.011,.069,length(vec2(x*.67,v-.234375))));
            early=mix(vec3(.972,.733,.483),early,smoothstep(.009,.058,length(vec2(x,v-.46484))));
            float low=max(gold,1.-smoothstep(.087,.51,sun.y));
            return mix(mix(noon,early,low),cloudy,weather);
        }

        """;  // ↳ Ergänzt das Feld Panorama
}  // ↳ Ende von WorldView
