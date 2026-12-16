using Godot;
namespace Tal;

public partial class WeatherView
{
    internal void SkyLight(SolarCycle sun,float clouds,float distance)
    {
        if(!horizon.Visible)return;
        // The cloud band is camera-centred. Keep it inside the far plane even on low.
        horizon.Scale=Vector3.One*(distance/530f);
        var mat=(ShaderMaterial)horizon.MaterialOverride;
        mat.SetShaderParameter("sun_dir",sun.Direction);
        mat.SetShaderParameter("sky_time",new Vector4(sun.Day,sun.Amber,sun.BlueHour,sun.Moon));
        mat.SetShaderParameter("overcast",clouds);
    }
}

public partial class WeatherView
{
    internal static Texture2D CloudNoise=>densityMap??=Density();
}

public partial class WorldView
{
    // One small radiance map for the whole farm. The visible sun still follows
    // the precise orbit. Filtered light only changes appreciably over minutes.
    static Shader? atmosphere;
    ShaderMaterial? dome;
    Vector4 skyBand,skyBeam;
    bool showClouds;
    internal int SkyChanges {get;private set;}
    internal bool ReflectedSky=>env.ReflectedLightSource==Godot.Environment.ReflectionSource.Sky;
    void SkyQuality(int light,int reflections,bool clouds){
        var use=light>0||reflections>0;
        env.BackgroundMode=use?Godot.Environment.BGMode.Sky:Godot.Environment.BGMode.Color;
        env.AmbientLightSource=light==0?Godot.Environment.AmbientSource.Color:Godot.Environment.AmbientSource.Sky;
        env.ReflectedLightSource=reflections==0?Godot.Environment.ReflectionSource.Disabled:Godot.Environment.ReflectionSource.Sky;
        env.AmbientLightSkyContribution=light==0?0:light==1?.46f:.61f;
        showClouds=clouds;
        if(!use){PanoramaQuality(false);return;}
        if(dome==null){
            dome=new(){Shader=atmosphere??=new Shader{Code=Atmosphere}};
            dome.SetShaderParameter("density_map",WeatherView.CloudNoise);
            env.Sky=new Sky{SkyMaterial=dome,ProcessMode=Sky.ProcessModeEnum.Incremental};
        }
        PanoramaQuality(clouds&&Math.Max(light,reflections)>0);
        env.Sky.RadianceSize=Math.Max(light,reflections) switch{
            3=>Sky.RadianceSizeEnum.Size256,2=>Sky.RadianceSizeEnum.Size128,_=>Sky.RadianceSizeEnum.Size64 };
    }

    void IlluminateSky(SolarCycle sun,float clouds,float winter){
        if(dome==null||env.BackgroundMode!=Godot.Environment.BGMode.Sky)return;
        var d=sun.Direction;
        // Bound convolution work and avoid updating a cubemap while paused.
        var beam=new Vector4(d.X,d.Y,d.Z,clouds);
        var band=new Vector4(sun.Day,sun.Amber,winter,showClouds?1:0);
        if(SkyChanges!=0&&skyBand.DistanceSquaredTo(band)<.0009f&&skyBeam.DistanceSquaredTo(beam)<.0016f)return;
        dome.SetShaderParameter("solar",beam);
        dome.SetShaderParameter("season",band);
        skyBeam=beam;skyBand=band;SkyChanges++;
    }

    const string Atmosphere="""
        shader_type sky;
        """+Panorama+"""
        uniform sampler2D density_map : repeat_enable, filter_linear_mipmap;
        uniform vec4 solar;
        uniform vec4 season;
        void sky(){
            vec3 ray=EYEDIR;
            float day=season.x;
            float cloud=solar.w;
            float amber=season.y*(1.-cloud*.82);
            float towards=max(dot(ray,solar.xyz),0.);
            float elev=max(ray.y,0.);
            // Cooler zenith, bright horizon, forward scattering towards the key.
            vec3 zenith=mix(vec3(.027,.064,.148),vec3(.269,.542,.825),day);
            vec3 horizon=mix(vec3(.115,.161,.26),vec3(.846,.9,.937),day);
            vec3 mist=mix(vec3(.106,.154,.245),vec3(.726,.787,.829),day);
            horizon=mix(horizon,vec3(1.,.633,.338),amber*(.44+.5*towards));
            float air=1.-exp(-elev*3.71);
            vec3 radiance=mix(horizon,zenith,air);
            radiance=mix(radiance,mist*(1.-.207*elev),cloud*.91);
            vec2 uv=ray.xz/(.29+elev);
            if(season.w>.5){
                vec2 patch=texture(density_map,uv*.219+vec2(.21,.72)).rg;
                float second=texture(density_map,uv*.584+vec2(.472,.28)).r;
                float mass=patch.x*.74+.26*second;
                float limit=.686-cloud*.37;
                float opacity=smoothstep(limit-.085,limit+.093,mass);
                float lining=clamp(.48+.71*(patch.y-.5)+.57*(limit-mass)+towards*.38,0.,1.);
                vec3 bank=mix(mist*.79,mix(vec3(.214,.262,.376),vec3(1.,.985,.968),day),lining);
                radiance=mix(radiance,bank,opacity*smoothstep(.03,.32,elev));
            }
            if(panoramas&&day>.01&&season.w>.5){
                vec3 dome=read_dome(ray,solar.xyz,cloud,amber);
                float blend=smoothstep(.02,.63,day)*smoothstep(-.03,.22,elev);
                radiance=mix(radiance,dome,blend*(.79-.087*season.z));
            }
            vec3 beam=mix(vec3(1.,.96,.863),vec3(1.,.576,.25),amber);
            float energy=(.11+.89*day)*(1.-.86*cloud);
            radiance+=beam*(.17*pow(towards,7.)+.39*pow(towards,93.))*energy;
            // An unlit horizon strip separates the field from the sky in
            // reflections on metal, glass and wet ground, including winter.
            float edge=texture(density_map,ray.xz*.87).r;
            vec3 land=mix(vec3(.342,.403,.248),vec3(.702,.766,.812),season.z);
            land*=mix(vec3(.13,.19,.32),vec3(1.),day)*(.68+.57*edge);
            radiance=mix(land,radiance,smoothstep(-.09,.049+.079*edge,ray.y));
            if(AT_CUBEMAP_PASS){
                radiance+=beam*pow(towards,530.)*energy*1.35;
            }
            #if CURRENT_RENDERER == RENDERER_COMPATIBILITY
                COLOR=radiance;
            #else
                COLOR=pow(max(radiance,vec3(0.)),vec3(2.2));
            #endif
        }
        """;
}
