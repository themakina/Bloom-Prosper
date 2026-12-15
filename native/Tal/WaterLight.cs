namespace Tal;

// The same winds, skylight, clock and precipitation drive both the large
// peripheral water and the fish ponds. Do not sample a viewport texture.
internal static class WaterLight
{
    public const string Code="""
        global uniform vec4 bp_light;
        global uniform vec4 bp_wind;
        global uniform vec4 bp_weather;
        global uniform float bp_reflections;
        float rings(vec2 pos,float off){
            vec2 patch=floor(pos);
            float rnd=fract(sin(dot(patch,vec2(12.37,77.4)))*2975.91);
            float t=fract(bp_wind.w*1.74+off+rnd);
            vec2 centre=vec2(.37+.26*rnd,.44+.13*sin(6.28*rnd));
            float d=length(fract(pos)-centre);
            float delta=d-.36*t;
            return cos(delta*87.)*(1.-smoothstep(.015,.098,abs(delta)))*(1.-t);
        }
        vec3 atmosphere(vec3 ray){
            float clear=1.-bp_weather.w;
            vec3 horizon=mix(vec3(.067,.092,.19),vec3(.684,.778,.798),bp_light.w);
            vec3 zenith=mix(vec3(.039,.068,.137),vec3(.19,.447,.638),bp_light.w);
            vec3 sky=mix(horizon,zenith,clamp(.11+ray.y*.97,0.,1.));
            sky=mix(sky,horizon*vec3(.82,.88,.946),bp_weather.w*.87);
            float line=clamp(dot(ray,normalize(bp_light.xyz+vec3(0.,.0001,0.))),0.,1.);
            return sky+vec3(1.,.87,.57)*clear*bp_light.w*(.23*pow(line,26.)+.61*pow(line,210.));
        }
        vec2 capillary(vec2 p){
            vec2 d=bp_wind.xy;
            float a=dot(d,p)*13.-bp_wind.w*3.;
            float b=dot(vec2(-d.y,d.x),p)*6.+bp_wind.w*2.74;
            return vec2(sin(a+.73*sin(b)),cos(.61*a+1.17*b))*min(.08,bp_wind.z*.0061);
        }
        """;
}
