using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WeatherView  // ↳ Definiert die Klasse WeatherView
{  // ↳ Beginn von WeatherView
    internal void SkyLight(SolarCycle sun,float clouds,float distance)  // ↳ Definiert die Aktion SkyLight
    {  // ↳ Beginn von SkyLight
        if(!horizon.Visible)return;  // ↳ Beendet den Aufruf, falls !horizon.Visible
        // The cloud band is camera-centred. Keep it inside the far plane even on low.
        horizon.Scale=Vector3.One*(distance/530f);  // ↳ Setzt horizon.Scale auf Vector3.One*(distance/530f)
        var mat=(ShaderMaterial)horizon.MaterialOverride;  // ↳ Initialisiert mat mit (ShaderMaterial)horizon.MaterialOverride
        mat.SetShaderParameter("sun_dir",sun.Direction);  // ↳ Ruft mat.SetShaderParameter auf
        mat.SetShaderParameter("sky_time",new Vector4(sun.Day,sun.Amber,sun.BlueHour,sun.Moon));  // ↳ Ruft mat.SetShaderParameter auf
        mat.SetShaderParameter("overcast",clouds);  // ↳ Ruft mat.SetShaderParameter auf
    }  // ↳ Ende von SkyLight
}  // ↳ Ende von WeatherView

public partial class WeatherView  // ↳ Definiert die Klasse WeatherView
{  // ↳ Beginn von WeatherView
    internal static Texture2D CloudNoise=>densityMap??=Density();  // ↳ CloudNoise liefert densityMap??=Density()
}  // ↳ Ende von WeatherView

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    // Sun term of the engine's sky fog in the GL renderer: sRGB light colour through the same
    // cubic approximation as the GL shaders, times energy, PI and sun scatter. W carries the
    // aerial perspective. The sky shader adds it for the visible sky only.
    static Vector4 SkySun(Color light,float energy,float scatter,float aerial){  // ↳ Definiert SkySun mit Rückgabetyp Vector4
        if(scatter<=.001f)return new(0,0,0,aerial);  // ↳ Liefert eine neue Instanz mit (0,0,0,aerial), falls scatter<=.001f
        static float Linear(float c)=>c*(c*(c*.305306011f+.682171111f)+.012522878f);  // ↳ Definiert die lokale Funktion Linear
        float k=energy*Mathf.Pi*scatter;  // ↳ Initialisiert k mit energy*Mathf.Pi*scatter
        return new(Linear(light.R)*k,Linear(light.G)*k,Linear(light.B)*k,aerial);  // ↳ Liefert eine neue Instanz mit (Linear(light.R)*k,Linear(light.G)*k…
    }  // ↳ Ende von SkySun

    // One small radiance map for the whole farm. The visible sun still follows
    // the precise orbit. Filtered light only changes appreciably over minutes.
    static Shader? atmosphere;  // ↳ Legt atmosphere vom Typ Shader? an
    ShaderMaterial? dome;  // ↳ Legt dome vom Typ ShaderMaterial? an
    Vector4 skyBand,skyBeam;  // ↳ Legt skyBand, skyBeam vom Typ Vector4 an
    bool showClouds;  // ↳ Legt showClouds vom Typ bool an
    internal int SkyChanges {get;private set;}  // ↳ Definiert die Eigenschaft SkyChanges vom Typ int
    internal bool ReflectedSky=>env.ReflectedLightSource==Godot.Environment.ReflectionSource.Sky;  // ↳ ReflectedSky liefert env.ReflectedLightSource==Godot…
    void SkyQuality(int light,int reflections,bool clouds){  // ↳ Definiert die Aktion SkyQuality
        var use=light>0||reflections>0;  // ↳ Initialisiert use mit light>0||reflections>0
        env.BackgroundMode=use?Godot.Environment.BGMode.Sky:Godot.Environment.BGMode.Color;  // ↳ Setzt env.BackgroundMode auf je nach use entweder Godot.Environment… oder Godot.Environment…
        env.AmbientLightSource=light==0?Godot.Environment.AmbientSource.Color:Godot.Environment.AmbientSource.Sky;  // ↳ Setzt env.AmbientLightSource auf je nach light==0 entweder Godot.Environment… oder Godot.Environment…
        env.ReflectedLightSource=reflections==0?Godot.Environment.ReflectionSource.Disabled:Godot.Environment.ReflectionSource.Sky;  // ↳ Setzt env.ReflectedLightSource auf je nach reflections==0 entweder Godot.Environment… oder Godot.Environment…
        env.AmbientLightSkyContribution=light==0?0:light==1?.46f:.61f;  // ↳ Setzt env.AmbientLightSkyContributio… auf je nach light==0 entweder 0 oder light==1?.46f:…
        showClouds=clouds;  // ↳ Setzt showClouds auf clouds
        if(!use){PanoramaQuality(false);return;}  // ↳ Führt den Zweig aus, wenn !use
        if(dome==null){  // ↳ Führt den Zweig aus, wenn dome==null
            dome=new(){Shader=atmosphere??=new Shader{Code=Atmosphere}};  // ↳ Setzt dome auf eine neue Instanz mit ()
            dome.SetShaderParameter("density_map",WeatherView.CloudNoise);  // ↳ Ruft dome.SetShaderParameter auf
            env.Sky=new Sky{SkyMaterial=dome,ProcessMode=Sky.ProcessModeEnum.Incremental};  // ↳ Setzt env.Sky auf ein neues Objekt vom Typ Sky
        }  // ↳ Ende von Bedingung dome==null
        PanoramaQuality(clouds&&Math.Max(light,reflections)>0);  // ↳ Ruft PanoramaQuality auf
        env.Sky.RadianceSize=Math.Max(light,reflections) switch{  // ↳ Setzt env.Sky.RadianceSize auf den passenden Fall für Math.Max(light,reflections)
            3=>Sky.RadianceSizeEnum.Size256,2=>Sky.RadianceSizeEnum.Size128,_=>Sky.RadianceSizeEnum.Size64 };  // ↳ Für 3 gilt Sky.RadianceSizeEnum.Size256
    }  // ↳ Ende von SkyQuality

    void IlluminateSky(SolarCycle sun,float clouds,float winter){  // ↳ Definiert die Aktion IlluminateSky
        if(dome==null||env.BackgroundMode!=Godot.Environment.BGMode.Sky)return;  // ↳ Beendet den Aufruf, falls dome==null||env.BackgroundMode!=Godot…
        var d=sun.Direction;  // ↳ Initialisiert d mit sun.Direction
        // Bound convolution work and avoid updating a cubemap while paused.
        var beam=new Vector4(d.X,d.Y,d.Z,clouds);  // ↳ Initialisiert beam mit ein neues Objekt vom Typ Vector4
        var band=new Vector4(sun.Day,sun.Amber,winter,showClouds?1:0);  // ↳ Initialisiert band mit ein neues Objekt vom Typ Vector4
        if(SkyChanges!=0&&skyBand.DistanceSquaredTo(band)<.0009f&&skyBeam.DistanceSquaredTo(beam)<.0016f)return;  // ↳ Beendet den Aufruf, falls SkyChanges!=0&&skyBand.DistanceSquaredTo…
        dome.SetShaderParameter("solar",beam);  // ↳ Ruft dome.SetShaderParameter auf
        dome.SetShaderParameter("season",band);  // ↳ Ruft dome.SetShaderParameter auf
        skyBeam=beam;skyBand=band;SkyChanges++;  // ↳ Setzt skyBeam auf beam
    }  // ↳ Ende von IlluminateSky

    const string Atmosphere="""
        shader_type sky;
        #if CURRENT_RENDERER == RENDERER_COMPATIBILITY
        // Since Godot 4.8 (GH-107958) the depth fog also enters the radiance map that feeds
        // ambient light and reflections. Godot 4.5.1 only fogged the visible sky, and the light
        // of the farm is tuned for that. In the GL renderer the sky applies the sky fog of the
        // engine (fog_process in the GL sky shader) itself and only outside the cubemap pass.
        // Daylight sets bp_sky_fog and bp_sky_sun every frame. Forward+ keeps the engine fog.
        render_mode disable_fog;
        global uniform vec4 bp_sky_fog;
        global uniform vec4 bp_sky_sun;
        global uniform vec4 bp_light;
        // The GL renderer reads COLOR through this cubic sRGB approximation.
        vec3 gl_linear(vec3 c){return c*(c*(c*.305306011+.682171111)+.012522878);}
        vec3 gl_encoded(vec3 t){
            vec3 c=max(vec3(1.055)*pow(max(t,vec3(0.)),vec3(.416666667))-vec3(.055),vec3(0.));
            for(int i=0;i<3;i++)c=max(c-(gl_linear(c)-t)/(c*(c*.915918033+1.364342222)+.012522878),vec3(0.));
            return c;
        }
        #endif
        """+"\n"+Panorama+"""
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
                if(!AT_CUBEMAP_PASS&&bp_sky_fog.a>0.){
                    vec3 lit=gl_linear(radiance);
                    vec3 fog=mix(bp_sky_fog.rgb,lit,bp_sky_sun.a)+bp_sky_sun.rgb*pow(max(dot(ray,bp_light.xyz),0.),8.);
                    COLOR=gl_encoded(mix(lit,fog,bp_sky_fog.a));
                }
            #else
                COLOR=pow(max(radiance,vec3(0.)),vec3(2.2));
            #endif
        }
        """;  // ↳ Ergänzt das Feld Atmosphere
}  // ↳ Ende von WorldView
