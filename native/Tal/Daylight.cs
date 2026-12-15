using Godot;
using Choice=Tal.VisualSettings.Key;
namespace Tal;

public partial class WorldView
{
    int waterDetail;
    internal int DrawnGrass => land.DrawnGrass;
    float overcast=-1;
    float mist;
    internal void ApplyVisuals(VisualSettings settings)
    {
        waterDetail=settings[Choice.Water];
        sun.DirectionalShadowMaxDistance=settings[Choice.Distance] switch{0=>38,1=>72,2=>105,_=>145};
        sun.DirectionalShadowBlendSplits=settings[Choice.Shadows]>=2;
        sun.ShadowBias=.06f;
        sun.ShadowNormalBias=1.28f;
        env.FogEnabled=settings[Choice.Fog]!=0;
        weather.Configure(settings[Choice.Weather],settings[Choice.Clouds]!=0);
        land.Density(settings[Choice.Grass]);
    }

    // A continuous sun arc. Colour, direction, fill and fog share the same
    // clock. The view never changes biological shading, weather or water.
    float Illuminate(Valley v,float hour,float dt)
    {
        var sky=v.F.Weather;
        float cover=sky switch{"rain"=>.95f,"mist"=>.8f,"cloud"=>.62f,"snow"=>.86f,_=>.06f};
        float amount=sky=="mist"?1:0;
        bool first=overcast<0;
        overcast=first?cover:Mathf.MoveToward(overcast,cover,dt*.48f);
        mist=first?amount:Mathf.MoveToward(mist,amount,dt*.4f);
        float angle=(hour-5.3f)*Mathf.Pi/14;
        float height=hour is >=5.3f and <=19.3f?Mathf.Max(0,Mathf.Sin(angle)):0;
        float light=Mathf.SmoothStep(4.6f,7.4f,hour)*(1-Mathf.SmoothStep(17.4f,20.2f,hour));
        float warmth=Mathf.SmoothStep(.035f,.42f,height)*(1-Mathf.SmoothStep(.44f,.86f,height))*(1-overcast);
        float amber=Mathf.SmoothStep(4.9f,5.95f,hour)*(1-Mathf.SmoothStep(18.8f,19.8f,hour))*
            (1-Mathf.SmoothStep(.21f,.64f,height))*(1-.76f*overcast);
        float direction=Math.Clamp((hour-5.3f)/14,0,1);
        sun.RotationDegrees=new(-9-52*height,-76+direction*163,0);
        sun.LightEnergy=(.25f+.94f*Mathf.Sqrt(height))*light*(1-.79f*overcast);
        sun.LightColor=new Color("fff7e7").Lerp(new Color("ffae68"),amber).Lerp(new Color("ebf2ff"),overcast*.7f);
        sun.ShadowOpacity=.87f-.3f*overcast;
        env.AmbientLightEnergy=.245f+.37f*light+.078f*overcast*light;
        env.AmbientLightColor=new Color("91afd7").Lerp(new Color("d4e2f0"),light).Lerp(new Color("ffdab6"),.26f*warmth);
        env.BackgroundColor=new Color("132541").Lerp(new Color("a6d2ed"),light)
            .Lerp(new Color("f6b47a"),.63f*amber).Lerp(new Color("acb9c2"),overcast*.7f*light);
        env.FogLightColor=new Color("263754").Lerp(new Color("c6d9e1"),light)
            .Lerp(new Color("ffbe87"),.6f*amber).Lerp(new Color("bbc7cf"),light*.64f*overcast);
        env.FogDensity=.00185f+.0017f*overcast+.0071f*mist+.00082f*warmth;
        return light;
    }
}
