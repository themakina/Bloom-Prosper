using Godot;  // ↳ Importiert Godot
using Choice=Tal.VisualSettings.Key;  // ↳ Verwendet Choice als Kürzel für Tal.VisualSettings.Key
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    int waterDetail;  // ↳ Legt waterDetail vom Typ int an
    internal int DrawnGrass=>land.DrawnGrass;  // ↳ DrawnGrass liefert land.DrawnGrass
    internal bool MeadowReadsGround=>land.MeadowReadsGround;  // ↳ MeadowReadsGround liefert land.MeadowReadsGround
    internal bool DepthPass=>lens.DepthPass;  // ↳ DepthPass liefert lens.DepthPass
    internal float Haze=>lens.Density;  // ↳ Haze liefert lens.Density
    // Share of the golden grade that the last frame handed to the lens.
    internal float GoldenLight {get;private set;}  // ↳ Definiert die Eigenschaft GoldenLight vom Typ float
    // Anteil des Gegenlichts, um den sich die Belichtung zuletzt geöffnet hat (BP-103.06).
    internal float Backlight {get;private set;}  // ↳ Null bei abgewandter Kamera, hoher Sonne, Wolken oder Schnee.
    // Belichtung und Abenddunst des letzten Bildes für die Proben.
    internal float Exposure=>env.TonemapExposure;  // ↳ Liest den zuletzt gesetzten Wert der Tonwertkurve.
    internal float DuskHaze {get;private set;}  // ↳ Abenddunst vor der Übergabe an den Linsenpass.
    // Dunst des letzten Bildes für die Probe der klaren Morgenluft (BP-103.03): Dichte je Meter
    // wie beim früheren exponentiellen Nebel und Anteil der klaren Luft über dem Hof.
    internal float Extinction {get;private set;}  // ↳ Dichte je Meter, aus der Dunstweite und Belichtungsanhebung folgen.
    internal float ClearAir {get;private set;}  // ↳ Eins bei Sonne ohne Abenddunst, null bei Nebel, Regen und Schnee.
    internal (float Begin,float End,float Curve,float Peak) DepthFog=>(env.FogDepthBegin,env.FogDepthEnd,env.FogDepthCurve,env.FogDensity);  // ↳ Tiefennebel so, wie Godot ihn zeichnet.
    internal bool DepthMode=>env.FogMode==Godot.Environment.FogModeEnum.Depth;  // ↳ Wahr, solange der Nebel nach Entfernung statt exponentiell wirkt.
    float overcast=-1;  // ↳ Initialisiert overcast mit -1
    float mist;  // ↳ Legt mist vom Typ float an
    int lightQuality=1;  // ↳ Initialisiert lightQuality mit 1
    int scattering;  // ↳ Legt scattering vom Typ int an
    internal bool LocalLight=>env.SsilEnabled;  // ↳ LocalLight liefert env.SsilEnabled
    internal bool Photograph;  // ↳ Legt Photograph vom Typ bool an
    readonly LensPass lens=new();  // ↳ Initialisiert lens mit eine neue Instanz mit ()
    readonly BloomAtmosphere gardenAir=new();  // ↳ Initialisiert gardenAir mit eine neue Instanz mit ()

    internal void ApplyVisuals(VisualSettings settings)  // ↳ Definiert die Aktion ApplyVisuals
    {  // ↳ Beginn von ApplyVisuals
        waterDetail=settings[Choice.Water];  // ↳ Setzt waterDetail auf settings[Choice.Water]
        Haven.Quality(settings[Choice.Textures],settings[Choice.Detail]);  // ↳ Ruft Haven.Quality auf
        Crops.SoilQuality(settings[Choice.Textures],settings[Choice.Detail]);  // ↳ Ruft Crops.SoilQuality auf
        life.Configure(settings[Choice.Particles]);  // ↳ Ruft life.Configure auf
        frame.Enable(settings[Choice.Frame]==1);  // ↳ Schaltet den Laubrahmen an den oberen Bildecken ein oder aus.
        int reflections=settings[Choice.Reflections];  // ↳ Initialisiert reflections mit settings[Choice.Reflections]
        // The shader samples the neighbourhood only from High upwards. Building
        // its height map reads mesh data back from the rendering server.
        bool needMap=reflections>=2;  // ↳ Initialisiert needMap mit reflections>=2
        if(needMap!=localMirrors){  // ↳ Führt den Zweig aus, wenn needMap!=localMirrors
            if(needMap)Mirrors.Update(valley,view);  // ↳ Ruft Mirrors.Update auf, falls needMap
            else Mirrors.Clear();  // ↳ Führt den Alternativzweig aus
            localMirrors=needMap;  // ↳ Setzt localMirrors auf needMap
        }  // ↳ Ende von Bedingung needMap!=localMirrors
        RenderingServer.GlobalShaderParameterSet("bp_reflections",(float)reflections);  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        lightQuality=settings[Choice.Lighting];  // ↳ Setzt lightQuality auf settings[Choice.Lighting]
        RenderingServer.GlobalShaderParameterSet("bp_detail",(float)settings[Choice.Detail]);  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        if(VisualSettings.Forward){  // ↳ Führt den Zweig aus, wenn VisualSettings.Forward
            int indirect=settings[Choice.Indirect];  // ↳ Initialisiert indirect mit settings[Choice.Indirect]
            env.SsilEnabled=indirect!=0;  // ↳ Setzt env.SsilEnabled auf indirect!=0
            env.SsilIntensity=.52f+indirect*.16f;  // ↳ Setzt env.SsilIntensity auf .52f+indirect*.16f
            env.SsilRadius=.57f+.38f*indirect;  // ↳ Setzt env.SsilRadius auf .57f+.38f*indirect
            env.SsilSharpness=.82f;  // ↳ Setzt env.SsilSharpness auf .82f
            env.SsilNormalRejection=1.1f;  // ↳ Setzt env.SsilNormalRejection auf 1.1f
            env.SsrEnabled=reflections>=2;  // ↳ Setzt env.SsrEnabled auf reflections>=2
            env.SsrMaxSteps=reflections==3?88:48;  // ↳ Setzt env.SsrMaxSteps auf je nach reflections==3 entweder 88 oder 48
            env.SsrDepthTolerance=.12f;  // ↳ Setzt env.SsrDepthTolerance auf .12f
            scattering=settings[Choice.Fog]==0?0:settings[Choice.Atmosphere];  // ↳ Setzt scattering auf je nach settings[Choice.Fog]==0 entweder 0 oder settings[Choice…
            env.VolumetricFogEnabled=scattering>0;  // ↳ Setzt env.VolumetricFogEnabled auf scattering>0
            env.VolumetricFogLength=68;  // ↳ Setzt env.VolumetricFogLength auf 68
            env.VolumetricFogSkyAffect=.06f;  // ↳ Setzt env.VolumetricFogSkyAffect auf .06f
            env.VolumetricFogAnisotropy=.53f;  // ↳ Setzt env.VolumetricFogAnisotropy auf .53f
            env.VolumetricFogAmbientInject=.22f;  // ↳ Setzt env.VolumetricFogAmbientInject auf .22f
            env.VolumetricFogTemporalReprojectionAmount=.74f;  // ↳ Setzt env.VolumetricFogTemporalRepro… auf .74f
        }  // ↳ Ende von Bedingung VisualSettings.Forward
        SkyQuality(lightQuality,settings[Choice.Reflections],settings[Choice.Clouds]!=0);  // ↳ Ruft SkyQuality auf
        sun.DirectionalShadowMaxDistance=settings[Choice.Distance] switch{0=>38,1=>72,2=>105,_=>145};  // ↳ Setzt sun.DirectionalShadowMaxDistan… auf den passenden Fall für settings[Choice.Distance]
        // Resolve the useful garden range with two cascades at medium.
        // Distant scenery need not enter four shadow maps at every quality.
        sun.DirectionalShadowMode=lightQuality switch{  // ↳ Setzt sun.DirectionalShadowMode auf den passenden Fall für lightQuality
            0=>DirectionalLight3D.ShadowMode.Orthogonal,  // ↳ Für 0 gilt DirectionalLight3D.ShadowMode.Orthogonal
            1=>DirectionalLight3D.ShadowMode.Parallel2Splits,  // ↳ Für 1 gilt DirectionalLight3D.ShadowMode…
            _=>DirectionalLight3D.ShadowMode.Parallel4Splits};  // ↳ Für _ gilt DirectionalLight3D.ShadowMode…
        sun.DirectionalShadowBlendSplits=lightQuality>=1;  // ↳ Setzt sun.DirectionalShadowBlendSpli… auf lightQuality>=1
        // Keep the nearest cascade across a bed and the worker's hands.
        // Set split radii in metres so a long view doesn't dilute the foreground.
        float reach=sun.DirectionalShadowMaxDistance;  // ↳ Initialisiert reach mit sun.DirectionalShadowMaxDistance
        sun.DirectionalShadowSplit1=lightQuality<2?Mathf.Min(.31f,14.4f/reach):Mathf.Min(.147f,7.65f/reach);  // ↳ Setzt sun.DirectionalShadowSplit1 auf je nach lightQuality<2 entweder Mathf.Min(.31f,14… oder Mathf.Min(.147f,7…
        sun.DirectionalShadowSplit2=Mathf.Min(.34f,29.3f/reach);  // ↳ Setzt sun.DirectionalShadowSplit2 auf den kleineren Wert aus (.34f,29.3f/reach)
        sun.DirectionalShadowSplit3=.55f;  // ↳ Setzt sun.DirectionalShadowSplit3 auf .55f
        sun.DirectionalShadowFadeStart=.81f;  // ↳ Setzt sun.DirectionalShadowFadeStart auf .81f
        sun.ShadowBias=.031f;  // ↳ Setzt sun.ShadowBias auf .031f
        sun.ShadowNormalBias=lightQuality>=2?.447f:.619f;  // ↳ Setzt sun.ShadowNormalBias auf je nach lightQuality>=2 entweder .447f oder .619f
        sun.ShadowBlur=lightQuality switch{0=>.85f,1=>1f,2=>1.15f,_=>1.24f};  // ↳ Setzt sun.ShadowBlur auf den passenden Fall für lightQuality
        if(RenderingServer.GetCurrentRenderingMethod()!="gl_compatibility")  // ↳ Ruft RenderingServer.DirectionalSoftShadowFilterSetQuality auf, falls RenderingServer.GetCurrentRenderingMetho…
            RenderingServer.DirectionalSoftShadowFilterSetQuality((RenderingServer.ShadowQuality)(lightQuality+2));  // ↳ Ruft RenderingServer.DirectionalSoftShadowFilterSetQuality auf
        env.FogEnabled=settings[Choice.Fog]!=0;  // ↳ Setzt env.FogEnabled auf settings[Choice.Fog]!=0
        env.FogSkyAffect=.38f;  // ↳ Setzt env.FogSkyAffect auf .38f
        env.FogSunScatter=.115f;  // ↳ Setzt env.FogSunScatter auf .115f
        env.FogHeight=1.35f;  // ↳ Setzt env.FogHeight auf 1.35f
        env.GlowEnabled=settings[Choice.Glow]>0;  // ↳ Setzt env.GlowEnabled auf settings[Choice.Glow]>0
        env.GlowIntensity=settings[Choice.Glow]==1?.19f:.34f;  // ↳ Setzt env.GlowIntensity auf je nach settings[Choice.Glow]==1 entweder .19f oder .34f
        env.GlowHdrThreshold=.87f;  // ↳ Setzt env.GlowHdrThreshold auf .87f
        env.GlowBloom=.012f;  // ↳ Setzt env.GlowBloom auf .012f
        Eye.Far=settings[Choice.View] switch{0=>210,1=>360,2=>465,_=>550};  // ↳ Setzt Eye.Far auf den passenden Fall für settings[Choice.View]
        weather.Configure(settings[Choice.Weather],settings[Choice.Clouds]!=0);  // ↳ Ruft weather.Configure auf
        land.Density(settings[Choice.Grass]);  // ↳ Ruft land.Density mit settings[Choice.Grass] auf
        land.ReliefQuality(settings[Choice.Terrain]);  // ↳ Ruft land.ReliefQuality auf
        GetViewport().TextureMipmapBias=settings[Choice.Textures] switch{0=>1.15f,1=>.08f,2=>-.24f,_=>-.265f};  // ↳ Setzt GetViewport().TextureMipmapBia… auf den passenden Fall für settings[Choice.Textures]
        PlantQuality(settings[Choice.Plants]);  // ↳ Ruft PlantQuality auf
        lens.Configure(Eye,settings);  // ↳ Ruft lens.Configure auf
    }  // ↳ Ende von ApplyVisuals

    float Illuminate(Valley v,float hour,float dt)  // ↳ Definiert Illuminate mit Rückgabetyp float
    {  // ↳ Beginn von Illuminate
        float cover=v.F.Weather switch{"rain"=>.95f,"mist"=>.8f,"cloud"=>.62f,"snow"=>.86f,_=>.06f};  // ↳ Initialisiert cover mit den passenden Fall für v.F.Weather
        float amount=v.F.Weather=="mist"?1:0;  // ↳ Initialisiert amount mit je nach v.F.Weather=="mist" entweder 1 oder 0
        bool first=overcast<0;  // ↳ Initialisiert first mit overcast<0
        overcast=first?cover:Mathf.MoveToward(overcast,cover,dt*.48f);  // ↳ Setzt overcast auf je nach first entweder cover oder Mathf.MoveToward…
        mist=first?amount:Mathf.MoveToward(mist,amount,dt*.4f);  // ↳ Setzt mist auf je nach first entweder amount oder Mathf.MoveToward…
        var sky=SolarCycle.At(v.F.Season,v.F.Date,v.F.Options.Length,hour);  // ↳ Initialisiert sky mit SolarCycle.At(v.F.Season,v.F.Date,v.F…
        float day=sky.Day;  // ↳ Initialisiert day mit sky.Day
        IlluminateSky(sky,overcast,v.F.Season==3?1:0);  // ↳ Ruft IlluminateSky auf
        float shoulder=1-Mathf.SmoothStep(.17f,.71f,sky.Height);  // ↳ Initialisiert shoulder mit 1-Mathf.SmoothStep(.17f,.71f,sky.Height)
        float gold=Math.Max(sky.Amber,.89f*shoulder*sky.Day)*(1-.79f*overcast);  // ↳ Initialisiert gold mit Math.Max(sky.Amber,.89f*shoulder*sky.Day)*…
        sun.Rotation=sky.Angles;  // ↳ Setzt sun.Rotation auf sky.Angles
        float moisture=weather.Wet(v.S.Water.OpenGround*.01f);  // ↳ Initialisiert moisture mit weather.Wet(v.S.Water.OpenGround*.01f)
        var air=gardenAir.Update(v,hour,sky.Height,weather.Wet(0),overcast);  // ↳ Initialisiert air mit gardenAir.Update(v,hour,sky.Height,weather…
        float evaporation=Math.Max(air.W,Mathf.SmoothStep(.47f,.9f,moisture))*Mathf.SmoothStep(4.5f,6.8f,hour)*  // ↳ Initialisiert evaporation mit Math.Max(air.W,Mathf.SmoothStep(.47f,.9f…
            (1-Mathf.SmoothStep(7.5f,10f,hour))*(v.F.Season==3?0:1);  // ↳ Ergänzt den Wert für evaporation
        float haze=Math.Max(sky.Morning*(.19f+.32f*moisture+.49f*air.W),evaporation*.76f)*(1-overcast);  // ↳ Initialisiert haze mit Math.Max(sky.Morning*(.19f+.32f*moisture+…
        float peak=SunPosition.At(v.F.Season,v.F.Date,v.F.Options.Length,12.05f).Height;  // ↳ Tageshöchststand für Goldton und Abenddunst.
        float glow=sky.Glow(peak,overcast,v.SnowCover);  // ↳ Anteil der tiefen Sonne an einem klaren Tag außerhalb des Winters.
        // Abenddunst: Über trockenem Boden streuen Staub und Blütenstaub die
        // tiefe Abendsonne. Der Morgendunst bleibt beim Tau des Vormittags.
        DuskHaze=hour>12.05f?glow*(.26f+.18f*(1-moisture)):0;  // ↳ Trockener Boden verstärkt den Dunst, nasser Boden schwächt ihn.
        haze=Math.Max(haze,DuskHaze);  // ↳ Dunst und Lichtstrahlen im Linsenpass übernehmen den stärkeren Anteil.
        // Gegenlicht: Blickt die Kamera zur tiefen Sonne, zeigen die sichtbaren
        // Flächen ihre Schattenseite. Die Belichtung öffnet sich wie das Auge.
        var ahead=-Eye.GlobalBasis.Z;  // ↳ Blickrichtung der Spielkamera.
        var level=new Vector2(ahead.X,ahead.Z).Normalized();  // ↳ Blickrichtung ohne Neigung, damit die Schrägsicht zählt wie die flache Sicht.
        var toward=new Vector2(sky.Direction.X,sky.Direction.Z).Normalized();  // ↳ Himmelsrichtung der Sonne ohne ihre Höhe.
        Backlight=sky.Low*Mathf.SmoothStep(.15f,.85f,level.Dot(toward))  // ↳ Voll ab etwa 30 Grad Abstand zur Sonne, null ab etwa 80 Grad zur Seite.
            *(1-Mathf.SmoothStep(.06f,.7f,overcast))*(1-Math.Clamp(v.SnowCover,0,1));  // ↳ Wolken und Schneedecke hellen die Schattenseiten selbst auf.
        // Exposure is driven by the same sky as the lights. Keep windows and
        // wet reflections from blooming while retaining a cool fill at dusk.
        env.TonemapMode=Godot.Environment.ToneMapper.Filmic;  // ↳ Setzt env.TonemapMode auf Godot.Environment.ToneMapper.Filmic
        env.TonemapWhite=4.4f;  // ↳ Setzt env.TonemapWhite auf 4.4f
        env.TonemapExposure=1.085f+.137f*overcast+.113f*sky.BlueHour+.068f*gold+.3f*Backlight;  // ↳ Im Gegenlicht öffnet sich die Belichtung um bis zu 0,3.
        sun.LightEnergy=sky.Beam(overcast)*(1-.1f*haze)*(1+(1.068f+.458f*gold)*day*(1-overcast));  // ↳ Setzt sun.LightEnergy auf sky.Beam(overcast)*(1-.1f*haze)*(1+(1.068f…
        sun.LightColor=new Color("ffefd8").Lerp(new Color("ffc278"),gold)  // ↳ Setzt sun.LightColor auf new Color("ffefd8").Lerp(new Color…
            .Lerp(new Color("e2ecff"),overcast*.74f).Lerp(new Color("91b9ff"),sky.Moon);  // ↳ Ergänzt die Argumente von new Color("ffefd8").Lerp(new…
        sun.ShadowEnabled=sun.LightEnergy>.022f&&(lightQuality!=0||sky.Moon<.2f);  // ↳ Setzt sun.ShadowEnabled auf sun.LightEnergy>.022f&&(lightQuality!…
        sun.ShadowOpacity=.96f-.34f*overcast;  // ↳ Setzt sun.ShadowOpacity auf .96f-.34f*overcast
        // A cool hemispherical fill preserves the difference between lit and shaded walls.
        env.AmbientLightEnergy=.224f+.102f*day-.041f*gold+.324f*overcast*day+.048f*sky.BlueHour+.167f*weather.Flash;  // ↳ Setzt env.AmbientLightEnergy auf .224f+.102f*day-.041f*gold+…
        env.AmbientLightColor=new Color("819fcd").Lerp(new Color("c7dcf3"),day)  // ↳ Setzt env.AmbientLightColor auf new Color("819fcd").Lerp(new Color…
            .Lerp(new Color("b0b3d3"),sky.BlueHour*.6f).Lerp(new Color("dfd0c3"),.34f*gold);  // ↳ Ergänzt die Argumente von new Color("819fcd").Lerp(new…
        env.BackgroundColor=new Color("0d1c39").Lerp(new Color("72b6da"),day)  // ↳ Setzt env.BackgroundColor auf new Color("0d1c39").Lerp(new Color…
            .Lerp(new Color("ffb584"),.64f*gold).Lerp(new Color("a6b5c3"),overcast*.82f*day);  // ↳ Ergänzt die Argumente von new Color("0d1c39").Lerp(new…
        env.FogLightColor=new Color("253c60").Lerp(new Color("bfd8e1"),day)  // ↳ Setzt env.FogLightColor auf new Color("253c60").Lerp(new Color…
            .Lerp(new Color("efb083"),.7f*gold).Lerp(new Color("afbec8"),day*.72f*overcast);  // ↳ Ergänzt die Argumente von new Color("253c60").Lerp(new…
        Extinction=.00093f+.00216f*overcast+.0068f*mist+.00048f*gold+.00135f*haze;  // ↳ Dunstdichte je Meter wie beim früheren exponentiellen Nebel.
        env.FogHeightDensity=.0085f*mist+sky.Morning*.00085f*(1-.6f*overcast)+.0038f*haze;  // ↳ Setzt env.FogHeightDensity auf .0085f*mist+sky.Morning*.00085f*(1-…
        if(scattering>0){  // ↳ Führt den Zweig aus, wenn scattering>0
            env.VolumetricFogDensity=(.00014f+.00175f*haze+.0033f*mist+.00041f*overcast)*scattering;  // ↳ Setzt env.VolumetricFogDensity auf (.00014f+.00175f*haze+.0033f*mist+…
            env.VolumetricFogAlbedo=new Color("a6c4df").Lerp(new Color("ffe6b4"),gold);  // ↳ Setzt env.VolumetricFogAlbedo auf new Color("a6c4df").Lerp(new Color…
            Extinction*=.74f;  // ↳ Das räumliche Streulicht übernimmt ein Viertel des Dunsts.
        }  // ↳ Ende von Bedingung scattering>0
        // Klare Morgenluft wie im Zielbild: Der frühere exponentielle Nebel legte schon an der Kamera
        // einen milchigen Schleier über Hof und Beete. Godots Tiefennebel folgt ihm bis zur Dunstweite
        // auf etwa ein Zehntel genau, wenn die Dunsttiefe dort zwischen 1,25 und 2,5 liegt und die Kurve
        // mit ihr flacher wird. Bei klarer Luft setzt der Dunst erst hinter 24 m ein. Nebel, Regen, Schnee,
        // dichte Wolken und der Abenddunst der tiefen Sonne beginnen wie bisher an der Kamera.
        ClearAir=(1-mist)*(1-Mathf.SmoothStep(.3f,.9f,overcast))*(1-Mathf.SmoothStep(0,.3f,DuskHaze));  // ↳ Knapp die Hälfte bei Wolken, null bei Nebel, Regen, Schnee und Abenddunst.
        float range=Math.Clamp(Eye.Far,1.25f/Extinction,2.5f/Extinction);  // ↳ Dunstweite: die Sichtweite, bei dünner Luft weiter, bei Nebel kürzer.
        float depth=Extinction*range;  // ↳ Dunsttiefe an der Dunstweite zwischen 1,25 und 2,5.
        env.FogDepthBegin=24*ClearAir;  // ↳ Bei klarer Luft liegen die Beete der Startansicht vor dem Dunst.
        env.FogDepthEnd=range;  // ↳ Dort erreicht der Tiefennebel denselben Anteil wie der frühere Nebel.
        env.FogDepthCurve=.57f-.058f*depth;  // ↳ Angepasster Anstieg: dünne Luft fast gerade, Nebel steiler an der Kamera.
        env.FogDensity=1-Mathf.Exp(-depth);  // ↳ Im Tiefennebel ist die Dichte der Anteil an der Dunstweite.
        env.TonemapExposure*=1+75*Extinction*ClearAir;  // ↳ Ersetzt die Aufhellung durch den Schleier, am klaren Morgen etwa 14 Prozent.
        weather.SkyLight(sky,overcast,Eye.Far);  // ↳ Ruft weather.SkyLight auf
        var d=sky.Direction;  // ↳ Initialisiert d mit sky.Direction
        RenderingServer.GlobalShaderParameterSet("bp_light",new Vector4(d.X,d.Y,d.Z,day));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        // Sky fog for the visible sky in the GL renderer, see SkyLight.Atmosphere.
        var fog=env.FogLightColor.SrgbToLinear()*env.FogLightEnergy;  // ↳ Initialisiert fog mit env.FogLightColor.SrgbToLinear()*env…
        RenderingServer.GlobalShaderParameterSet("bp_sky_fog",new Vector4(fog.R,fog.G,fog.B,env.FogEnabled?env.FogSkyAffect:0));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        RenderingServer.GlobalShaderParameterSet("bp_sky_sun",SkySun(sun.LightColor,sun.LightEnergy,env.FogSunScatter,env.FogAerialPerspective));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        RenderingServer.GlobalShaderParameterSet("bp_weather",new Vector4(moisture,  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
            weather.Rain,v.SnowCover,overcast));  // ↳ Übergibt weather.Rain
        // Keep cultivar, grass and tree responses aligned with the same weather.
        float wind=v.F.Weather switch{"rain"=>1.19f,"snow"=>.76f,"cloud"=>.66f,"mist"=>.19f,_=>.44f};  // ↳ Initialisiert wind mit den passenden Fall für v.F.Weather
        Crops.Breeze(new(wind,Mathf.Round(weather.Rain*10)*.1f,v.F.Season==3?1:0,v.SnowCover));  // ↳ Ruft Crops.Breeze auf
        lens.Air(scattering>0?haze*.42f:haze,scattering>0?mist*.42f:mist);  // ↳ Ruft lens.Air auf
        // The golden grade extends the warm light of a low sun into the bright
        // morning and late afternoon. It fades towards the day's highest sun and
        // leaves dusk, a low winter arc, overcast skies and snow as they are.
        // Der Goldton der tiefen Sonne setzt ihn bis zum Untergang fort.
        GoldenLight=Math.Max(sky.Golden(peak,overcast,v.SnowCover),.8f*glow);  // ↳ Tiefe Sonne erhält höchstens 80 Prozent des Goldtons, die Dämmerung bleibt neutral.
        lens.Golden(GoldenLight);  // ↳ Ruft lens.Golden mit GoldenLight auf
        lens.Sunbreaks(Mirrors,Eye,d);  // ↳ Ruft lens.Sunbreaks auf
        lens.Frame(Eye,lensRange,Photograph,dt);  // ↳ Aufnahme und Weltmaterialien verwenden dieselbe Schärfeebene.
        return day;  // ↳ Liefert day
    }  // ↳ Ende von Illuminate
}  // ↳ Ende von WorldView
