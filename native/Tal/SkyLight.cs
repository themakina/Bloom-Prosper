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
