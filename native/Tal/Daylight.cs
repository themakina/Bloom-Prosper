using Godot;
using Choice=Tal.VisualSettings.Key;
namespace Tal;

public partial class WorldView
{
    int waterDetail;
    internal int DrawnGrass=>land.DrawnGrass;
    internal bool MeadowReadsGround=>land.MeadowReadsGround;
    internal bool DepthPass=>lens.DepthPass;
    internal float Haze=>lens.Density;
    // Share of the golden grade that the last frame handed to the lens.
    internal float GoldenLight {get;private set;}
    float overcast=-1;
    float mist;
    int lightQuality=1;
    int scattering;
    internal bool LocalLight=>env.SsilEnabled;
    internal bool Photograph;
    readonly LensPass lens=new();
    readonly BloomAtmosphere gardenAir=new();

    internal void ApplyVisuals(VisualSettings settings)
    {
        waterDetail=settings[Choice.Water];
        Haven.Quality(settings[Choice.Textures],settings[Choice.Detail]);
        Crops.SoilQuality(settings[Choice.Textures],settings[Choice.Detail]);
        life.Configure(settings[Choice.Particles]);
        int reflections=settings[Choice.Reflections];
        // The shader samples the neighbourhood only from High upwards. Building
        // its height map reads mesh data back from the rendering server.
        bool needMap=reflections>=2;
        if(needMap!=localMirrors){
            if(needMap)Mirrors.Update(valley,view);
            else Mirrors.Clear();
            localMirrors=needMap;
        }
        RenderingServer.GlobalShaderParameterSet("bp_reflections",(float)reflections);
        lightQuality=settings[Choice.Lighting];
        RenderingServer.GlobalShaderParameterSet("bp_detail",(float)settings[Choice.Detail]);
        if(VisualSettings.Forward){
            int indirect=settings[Choice.Indirect];
            env.SsilEnabled=indirect!=0;
            env.SsilIntensity=.52f+indirect*.16f;
            env.SsilRadius=.57f+.38f*indirect;
            env.SsilSharpness=.82f;
            env.SsilNormalRejection=1.1f;
            env.SsrEnabled=reflections>=2;
            env.SsrMaxSteps=reflections==3?88:48;
            env.SsrDepthTolerance=.12f;
            scattering=settings[Choice.Fog]==0?0:settings[Choice.Atmosphere];
            env.VolumetricFogEnabled=scattering>0;
            env.VolumetricFogLength=68;
            env.VolumetricFogSkyAffect=.06f;
            env.VolumetricFogAnisotropy=.53f;
            env.VolumetricFogAmbientInject=.22f;
            env.VolumetricFogTemporalReprojectionAmount=.74f;
        }
        SkyQuality(lightQuality,settings[Choice.Reflections],settings[Choice.Clouds]!=0);
        sun.DirectionalShadowMaxDistance=settings[Choice.Distance] switch{0=>38,1=>72,2=>105,_=>145};
        // Resolve the useful garden range with two cascades at medium.
        // Distant scenery need not enter four shadow maps at every quality.
        sun.DirectionalShadowMode=lightQuality switch{
            0=>DirectionalLight3D.ShadowMode.Orthogonal,
            1=>DirectionalLight3D.ShadowMode.Parallel2Splits,
            _=>DirectionalLight3D.ShadowMode.Parallel4Splits};
        sun.DirectionalShadowBlendSplits=lightQuality>=1;
        // Keep the nearest cascade across a bed and the worker's hands.
        // Set split radii in metres so a long view doesn't dilute the foreground.
        float reach=sun.DirectionalShadowMaxDistance;
        sun.DirectionalShadowSplit1=lightQuality<2?Mathf.Min(.31f,14.4f/reach):Mathf.Min(.147f,7.65f/reach);
        sun.DirectionalShadowSplit2=Mathf.Min(.34f,29.3f/reach);
        sun.DirectionalShadowSplit3=.55f;
        sun.DirectionalShadowFadeStart=.81f;
        sun.ShadowBias=.031f;
        sun.ShadowNormalBias=lightQuality>=2?.447f:.619f;
        sun.ShadowBlur=lightQuality switch{0=>.85f,1=>1f,2=>1.15f,_=>1.24f};
        if(RenderingServer.GetCurrentRenderingMethod()!="gl_compatibility")
            RenderingServer.DirectionalSoftShadowFilterSetQuality((RenderingServer.ShadowQuality)(lightQuality+2));
        env.FogEnabled=settings[Choice.Fog]!=0;
        env.FogSkyAffect=.38f;
        env.FogSunScatter=.115f;
        env.FogHeight=1.35f;
        env.GlowEnabled=settings[Choice.Glow]>0;
        env.GlowIntensity=settings[Choice.Glow]==1?.19f:.34f;
        env.GlowHdrThreshold=.87f;
        env.GlowBloom=.012f;
        Eye.Far=settings[Choice.View] switch{0=>210,1=>360,2=>465,_=>550};
        weather.Configure(settings[Choice.Weather],settings[Choice.Clouds]!=0);
        land.Density(settings[Choice.Grass]);
        land.ReliefQuality(settings[Choice.Terrain]);
        GetViewport().TextureMipmapBias=settings[Choice.Textures] switch{0=>1.15f,1=>.08f,2=>-.24f,_=>-.265f};
        PlantQuality(settings[Choice.Plants]);
        lens.Configure(Eye,settings);
    }

    float Illuminate(Valley v,float hour,float dt)
    {
        float cover=v.F.Weather switch{"rain"=>.95f,"mist"=>.8f,"cloud"=>.62f,"snow"=>.86f,_=>.06f};
        float amount=v.F.Weather=="mist"?1:0;
        bool first=overcast<0;
        overcast=first?cover:Mathf.MoveToward(overcast,cover,dt*.48f);
        mist=first?amount:Mathf.MoveToward(mist,amount,dt*.4f);
        var sky=SolarCycle.At(v.F.Season,v.F.Date,v.F.Options.Length,hour);
        float day=sky.Day;
        IlluminateSky(sky,overcast,v.F.Season==3?1:0);
        float shoulder=1-Mathf.SmoothStep(.17f,.71f,sky.Height);
        float gold=Math.Max(sky.Amber,.89f*shoulder*sky.Day)*(1-.79f*overcast);
        sun.Rotation=sky.Angles;
        float moisture=weather.Wet(v.S.Water.OpenGround*.01f);
        var air=gardenAir.Update(v,hour,sky.Height,weather.Wet(0),overcast);
        float evaporation=Math.Max(air.W,Mathf.SmoothStep(.47f,.9f,moisture))*Mathf.SmoothStep(4.5f,6.8f,hour)*
            (1-Mathf.SmoothStep(7.5f,10f,hour))*(v.F.Season==3?0:1);
        float haze=Math.Max(sky.Morning*(.19f+.32f*moisture+.49f*air.W),evaporation*.76f)*(1-overcast);
        // Exposure is driven by the same sky as the lights. Keep windows and
        // wet reflections from blooming while retaining a cool fill at dusk.
        env.TonemapMode=Godot.Environment.ToneMapper.Filmic;
        env.TonemapWhite=4.4f;
        env.TonemapExposure=1.085f+.137f*overcast+.113f*sky.BlueHour+.068f*gold;
        sun.LightEnergy=sky.Beam(overcast)*(1-.1f*haze)*(1+(1.068f+.458f*gold)*day*(1-overcast));
        sun.LightColor=new Color("ffefd8").Lerp(new Color("ffc278"),gold)
            .Lerp(new Color("e2ecff"),overcast*.74f).Lerp(new Color("91b9ff"),sky.Moon);
        sun.ShadowEnabled=sun.LightEnergy>.022f&&(lightQuality!=0||sky.Moon<.2f);
        sun.ShadowOpacity=.96f-.34f*overcast;
        // A cool hemispherical fill preserves the difference between lit and shaded walls.
        env.AmbientLightEnergy=.224f+.102f*day-.041f*gold+.324f*overcast*day+.048f*sky.BlueHour+.167f*weather.Flash;
        env.AmbientLightColor=new Color("819fcd").Lerp(new Color("c7dcf3"),day)
            .Lerp(new Color("b0b3d3"),sky.BlueHour*.6f).Lerp(new Color("dfd0c3"),.34f*gold);
        env.BackgroundColor=new Color("0d1c39").Lerp(new Color("72b6da"),day)
            .Lerp(new Color("ffb584"),.64f*gold).Lerp(new Color("a6b5c3"),overcast*.82f*day);
        env.FogLightColor=new Color("253c60").Lerp(new Color("bfd8e1"),day)
            .Lerp(new Color("efb083"),.7f*gold).Lerp(new Color("afbec8"),day*.72f*overcast);
        env.FogDensity=.00093f+.00216f*overcast+.0068f*mist+.00048f*gold+.00135f*haze;
        env.FogHeightDensity=.0085f*mist+sky.Morning*.00085f*(1-.6f*overcast)+.0038f*haze;
        if(scattering>0){
            env.VolumetricFogDensity=(.00014f+.00175f*haze+.0033f*mist+.00041f*overcast)*scattering;
            env.VolumetricFogAlbedo=new Color("a6c4df").Lerp(new Color("ffe6b4"),gold);
            env.FogDensity*=.74f;
        }
        weather.SkyLight(sky,overcast,Eye.Far);
        var d=sky.Direction;
        RenderingServer.GlobalShaderParameterSet("bp_light",new Vector4(d.X,d.Y,d.Z,day));
        // Sky fog for the visible sky in the GL renderer, see SkyLight.Atmosphere.
        var fog=env.FogLightColor.SrgbToLinear()*env.FogLightEnergy;
        RenderingServer.GlobalShaderParameterSet("bp_sky_fog",new Vector4(fog.R,fog.G,fog.B,env.FogEnabled?env.FogSkyAffect:0));
        RenderingServer.GlobalShaderParameterSet("bp_sky_sun",SkySun(sun.LightColor,sun.LightEnergy,env.FogSunScatter,env.FogAerialPerspective));
        RenderingServer.GlobalShaderParameterSet("bp_weather",new Vector4(moisture,
            weather.Rain,v.SnowCover,overcast));
        // Keep cultivar, grass and tree responses aligned with the same weather.
        float wind=v.F.Weather switch{"rain"=>1.19f,"snow"=>.76f,"cloud"=>.66f,"mist"=>.19f,_=>.44f};
        Crops.Breeze(new(wind,Mathf.Round(weather.Rain*10)*.1f,v.F.Season==3?1:0,v.SnowCover));
        lens.Air(scattering>0?haze*.42f:haze,scattering>0?mist*.42f:mist);
        // The golden grade extends the warm light of a low sun into the bright
        // morning and late afternoon. It fades towards the day's highest sun and
        // leaves dusk, a low winter arc, overcast skies and snow as they are.
        float peak=SunPosition.At(v.F.Season,v.F.Date,v.F.Options.Length,12.05f).Height;
        GoldenLight=sky.Golden(peak,overcast,v.SnowCover);
        lens.Golden(GoldenLight);
        lens.Sunbreaks(Mirrors,Eye,d);
        lens.Frame(Eye,radius,Photograph,dt);
        return day;
    }
}
