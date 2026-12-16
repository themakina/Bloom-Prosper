using Godot;
using static System.MathF;
namespace Tal;

// The calendar is compressed, so map its four equal seasons to a year at 51° N.
// Geometry and day length are shared with the simulated microclimate.
internal readonly record struct SolarCycle(Vector3 Angles, float Height, float Day,
    float Amber, float BlueHour, float Moon, float Season, float Morning)
{
    internal static SolarCycle At(int season,int date,int length,float hour)
    {
        var sun=SunPosition.At(season,date,length,hour);
        float year=sun.Year,height=sun.Height,azimuth=sun.Azimuth;
        float day=Mathf.SmoothStep(-.145f,.12f,height);
        float warmth=Mathf.SmoothStep(-.119f,.046f,height)*(1-Mathf.SmoothStep(.11f,.48f,height));
        float blue=Mathf.SmoothStep(-.26f,-.11f,height)*(1-Mathf.SmoothStep(-.09f,.07f,height));
        float moon=1-Mathf.SmoothStep(-.19f,-.025f,height);
        // Share one shadow atlas. During twilight the key light is below its
        // visibility threshold before it traverses to the opposite hemisphere.
        float orbit=Mathf.SmoothStep(-.11f,-.025f,height);
        float tilt=Mathf.Lerp(.48f,Max(.142f,Asin(Math.Clamp(height,-1,1))+.125f*(1-Mathf.SmoothStep(.06f,.55f,height))),orbit);
        return new(new(-tilt,azimuth+PI*(1-orbit),0),height,day,warmth,blue,moon,year,
            hour<12.05f?Mathf.SmoothStep(-.12f,.01f,height)*(1-Mathf.SmoothStep(.06f,.34f,height)):0f);
    }

    internal float Beam(float cloud)
        =>(.27f+.89f*Sqrt(Max(0,Height)))*Mathf.SmoothStep(-.036f,.059f,Height)*(1-.89f*cloud)
            +Moon*(.125f-.095f*cloud);
    internal Vector3 Direction=>Basis.FromEuler(Angles).Z;
    // Share of the golden grade on a bright morning or late afternoon. It fades
    // towards the highest sun of the day and under clouds and snow, so noon,
    // dusk and a low winter arc keep their neutral light.
    internal float Golden(float peak,float overcast,float snow)
        =>Mathf.SmoothStep(.26f,.5f,Height)*(1-Mathf.SmoothStep(.62f,.9f,Height/Max(.05f,peak)))
            *(1-Mathf.SmoothStep(.06f,.7f,overcast))*(1-Math.Clamp(snow,0,1));
}
