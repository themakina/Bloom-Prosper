using Godot;
namespace Tal;

// Optional maps load as a complete family. A profile change can unload a
// family mid-request. Drain the completed operation without binding stale data.
internal sealed class MapFamily(params string[] paths)
{
    readonly Texture2D?[] maps=new Texture2D?[paths.Length];
    readonly bool[] pending=new bool[paths.Length];
    bool wanted,changedOnMain;
    public bool Ready=>wanted&&maps.All(t=>t!=null);
    public Texture2D this[int i]=>maps[i]!;
    public void Request(bool enabled){
        if(wanted==enabled)return;
        wanted=enabled;
        if(!enabled){Array.Clear(maps);return;}
        for(int i=0;i<paths.Length;i++){
            if(pending[i])continue;
            // The verification renderer has no GPU upload queue. Concurrent
            // texture creation can race its dummy texture storage.
            if(DisplayServer.GetName()=="headless"){
                maps[i]=GD.Load<Texture2D>(paths[i]);
                changedOnMain=true;
                continue;
            }
            pending[i]=ResourceLoader.LoadThreadedRequest(paths[i],"Texture2D")==Error.Ok;
            if(!pending[i])GD.PushWarning("Grundmaterial bleibt aktiv. Karte fehlt "+paths[i]);
        }
    }
    public bool Poll(){
        bool changed=changedOnMain;changedOnMain=false;
        for(int i=0;i<paths.Length;i++){
            if(!pending[i])continue;
            var state=ResourceLoader.LoadThreadedGetStatus(paths[i]);
            if(state==ResourceLoader.ThreadLoadStatus.InProgress)continue;
            pending[i]=false;
            if(state!=ResourceLoader.ThreadLoadStatus.Loaded){
                GD.PushWarning("Grundmaterial bleibt aktiv. Ladefehler "+paths[i]);
                continue;
            }
            var texture=ResourceLoader.LoadThreadedGet(paths[i]) as Texture2D;
            if(wanted){maps[i]=texture;changed=true;}
        }
        return changed;
    }
}

public partial class WorldView
{
    static readonly MapFamily daylightMaps=new(
        Haven.Select("Licht","Himmel").Panorama,
        Haven.Select("Licht","Himmel","*","Wolken").Panorama,
        Haven.Select("Licht","Himmel","*","Dämmerung").Panorama);
    static readonly string[] skies=["high_sun","grey_sky","low_sun"];
    internal bool PanoramaActive {get;private set;}
    internal static bool PanoramaSupport=>RenderingServer.HasOsFeature("bptc");
    void PanoramaQuality(bool active){
        daylightMaps.Request(active&&PanoramaSupport);
        PollPanorama();
    }
    static readonly List<WeakReference<ShaderMaterial>> mirrors=[];
    static bool reflected;
    static void BindSky(ShaderMaterial target,bool use){
        for(int i=0;i<skies.Length;i++)
            target.SetShaderParameter(skies[i],use?daylightMaps[i]:default(Variant));
        target.SetShaderParameter("panoramas",use);
    }
    internal static void MirrorSky(ShaderMaterial target){
        mirrors.RemoveAll(w=>!w.TryGetTarget(out var old)||!GodotObject.IsInstanceValid(old));
        mirrors.Add(new(target));
        BindSky(target,daylightMaps.Ready);
    }
    void PollPanorama(){
        daylightMaps.Poll();
        bool use=daylightMaps.Ready&&dome!=null;
        if(reflected!=use){
            reflected=use;
            foreach(var item in mirrors)
                if(item.TryGetTarget(out var target)&&GodotObject.IsInstanceValid(target))BindSky(target,use);
        }
        if(use==PanoramaActive||dome==null)return;
        BindSky(dome,use);
        PanoramaActive=use;
    }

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

        """;
}
