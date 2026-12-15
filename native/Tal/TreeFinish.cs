using Godot;
namespace Tal;

internal static class TreeFinish
{
    public static void Bind(ShaderMaterial finish)=>SurfaceSet.Load("bark_brown_02").Bind(finish,"bark");
    // Shared between orchard, forest and volunteer trees. A delayed spring
    // or a cold autumn shifts the bud window, evergreens bypass this curve.
    public const string Code="""
        uniform sampler2D bark_colour : filter_linear_mipmap_anisotropic,repeat_enable;
        uniform sampler2D bark_normal : filter_linear_mipmap,repeat_enable;
        uniform sampler2D bark_rough : filter_linear_mipmap,repeat_enable;
        vec3 bark(vec3 p,vec3 eye_up,inout vec3 normal,inout float rough){
            vec2 uv=vec2(p.x*.91+p.z*.74,p.y*.52);
            vec3 skin=texture(bark_colour,uv).rgb;
            vec2 ridge=texture(bark_normal,uv).rg*2.-1.;
            rough=clamp(texture(bark_rough,uv).r,.53,.96);
            vec3 tangent=cross(eye_up,normal);
            normal=normalize(normal+.48*(ridge.x*tangent+ridge.y*cross(normal,tangent)));
            return clamp((skin+vec3(.077))*vec3(2.49,2.81,3.36),vec3(.42),vec3(1.65));
        }
        vec3 phenology(vec2 root){
            float early=fract(dot(root,vec2(13.317,23.561)));
            float day=bp_season.y+.29*(early-.47)-bp_weather.z*.18+bp_weather.y*.03;
            float leaves=bp_season.x<.5?smoothstep(-.05,.32,day):
                bp_season.x<1.5?1.:bp_season.x<2.5?1.-smoothstep(.42,1.,day+bp_weather.z*.49):0.;
            float rust=bp_season.x<1.5?0.:smoothstep(.05,.71,day);
            float flower=smoothstep(.04,.27,day)*(1.-smoothstep(.5,.79,day));
            return vec3(leaves,rust,flower);
        }
        """;
}
