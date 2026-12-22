using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

internal static class TreeFinish  // ↳ Definiert die Klasse TreeFinish
{  // ↳ Beginn von TreeFinish
    public static void Bind(ShaderMaterial finish){Haven.Bark(finish);LeafoutMap.Bind(finish);}  // ↳ Rinde und Austriebskarte der Obstbäume.
    // Shared between orchard, forest and volunteer trees. A delayed spring
    // or a cold autumn shifts the bud window, evergreens bypass this curve.
    // Obstbäume mit beobachteter Winterruhe treiben im Frühling erst nach
    // ihrem Austrieb aus (LeafoutMap, BP-103.04), ohne Eintrag gilt der Kalender.
    // Wild- und Waldbäume bekommen den Austrieb ihrer Art über wild_leafout.
    public const string Code=SurfaceSet.Detail+"""
        global uniform vec4 bp_focus;
        global uniform vec4 bp_air;
        uniform sampler2D bark_colour : filter_linear_mipmap_anisotropic,repeat_enable;
        uniform sampler2D bark_normal : filter_linear_mipmap,repeat_enable;
        uniform sampler2D bark_rough : filter_linear_mipmap,repeat_enable;
        uniform sampler2D leafout : hint_default_transparent,filter_nearest,repeat_disable;
        // Blend perpendicular projections around trunks and boughs. Object
        // normals keep the scale of the grain independent of the camera.
        vec3 bark(vec3 p,vec3 axis,vec3 pos,inout vec3 normal,inout float rough){
            float closeup=detail_weight(length(pos));
            vec3 w=abs(axis);
            w*=w; w*=w;
            w/=max(.0001,w.x+w.y+w.z);
            vec2 a=p.zy*vec2(1.27,.77);
            vec2 b=p.xy*vec2(1.27,.77);
            vec2 c=p.xz*1.17;
            vec3 skin=texture(bark_colour,a).rgb*w.x+texture(bark_colour,b).rgb*w.z+texture(bark_colour,c).rgb*w.y;
            float furrows=texture(bark_rough,a).r*w.x+texture(bark_rough,b).r*w.z+texture(bark_rough,c).r*w.y;
            float cracks=smoothstep(.22,.71,furrows);
            float base=1.-smoothstep(.07,1.15,p.y+.13*sin(p.x*11.+p.z*9.));
            float shelter=base*smoothstep(.4,.72,furrows+.21*axis.z+.11*sin(p.y*8.+p.z*5.));
            float wet=clamp(bp_air.y*(.47+.41*base+.18*axis.y)+.41*bp_weather.y,0.,1.);
            rough=clamp(.24+.78*furrows-.27*wet,.37,.98);
            if(closeup>.01){
                vec2 x=texture(bark_normal,a).rg*2.-1.;
                vec2 y=texture(bark_normal,b).rg*2.-1.;
                vec2 z=texture(bark_normal,c).rg*2.-1.;
                normal=surface_normal(pos,normal,a,x,.69*w.x*closeup);
                normal=surface_normal(pos,normal,b,y,.69*w.z*closeup);
                normal=surface_normal(pos,normal,c,z,.69*w.y*closeup);
            }
            vec3 pigment=clamp((skin+vec3(.039))*vec3(2.87,3.04,3.56),vec3(.26),vec3(1.67));
            pigment*=mix(vec3(1.),vec3(.58,.942,.495),shelter);
            return pigment*(.83+.24*cracks)*(1.-.19*wet-.13*base);
        }
        // shift: Anteil des Frühlings bis zum Austrieb aus der Winterruhe, unter 0 gilt der Kalender.
        // spread: Streuung einzelner Kronen um diesen Tag, im Obstgarten eng, im Wald weiter.
        vec3 phenology_at(vec2 root,float shift,float spread){
            float early=fract(dot(root,vec2(13.317,23.561)));
            float day=bp_season.y+.29*(early-.47)-bp_weather.z*.18+bp_weather.y*.03;
            if(bp_season.x<.5&&shift>=0.)day=bp_season.y-shift+spread*(early-.5)+bp_weather.y*.03;
            float leaves=bp_season.x<.5?smoothstep(-.05,.32,day):
                bp_season.x<1.5?1.:bp_season.x<2.5?1.-smoothstep(.42,1.,day+bp_weather.z*.49):0.;
            float rust=bp_season.x<1.5?0.:smoothstep(.05,.71,day);
            float flower=smoothstep(.04,.27,day)*(1.-smoothstep(.5,.79,day));
            return vec3(leaves,rust,flower);
        }
        // Obstbäume lesen ihren Austrieb aus der Karte am Stamm, ohne Eintrag gilt der Kalender.
        vec3 phenology(vec2 root){
            float shift=-1.;
            ivec2 cell=ivec2(floor(root))+ivec2(36);
            if(bp_season.x<.5&&cell.x>=0&&cell.y>=0&&cell.x<72&&cell.y<72){
                vec4 rest=texelFetch(leafout,cell,0);
                if(rest.a>.5)shift=rest.r;
            }
            return phenology_at(root,shift,.06);
        }
        """;  // ↳ Ergänzt das Feld Code
}  // ↳ Ende von TreeFinish
