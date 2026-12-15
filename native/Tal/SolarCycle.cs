using Godot;
using static System.MathF;
namespace Tal;

// The calendar is compressed, so map its four equal seasons to a year at 51° N.
// This controls presentation only. The farm retains its own daylight and growth rules.
internal readonly record struct SolarCycle(Vector3 Angles, float Height, float Day,
    float Amber, float BlueHour, float Moon, float Season, float Morning)
{
    internal static SolarCycle At(int season,int date,int length,float hour)
    {
        float year=(season+(date-1f+(hour/24))/Max(1,length))*.25f;
        const float latitude=51*PI/180;
        float declination=.4091f*Sin(Tau*year);
        float meridian=(hour-12.05f)*PI/12;
        float height=Sin(latitude)*Sin(declination)+Cos(latitude)*Cos(declination)*Cos(meridian);
        float azimuth=Atan2(-Sin(meridian),Sin(latitude)*Cos(meridian)-Cos(latitude)*Tan(declination));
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
}
