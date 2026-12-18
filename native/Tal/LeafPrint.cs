using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Coordinates in the original, uncropped botanical sheets. Each half-width
// follows the blade from its petiole to the tip. Mapping the surface in leaf
// coordinates lets the creases and pores follow every bend and wilt.
internal static class LeafPrint  // ↳ Definiert die Klasse LeafPrint
{  // ↳ Beginn von LeafPrint
    internal static void Bind(ShaderMaterial material)  // ↳ Definiert die Aktion Bind
    {  // ↳ Beginn von Bind
        Haven.Get("Blatt").Bind(material,"broad");  // ↳ Ruft Bind auf
        Haven.Get("Blatt","gezähnt").Bind(material,"toothed");  // ↳ Ruft Bind auf
    }  // ↳ Ende von Bind

    internal const string Code="""
        uniform sampler2D broad_colour : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D broad_normal : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D broad_rough : filter_linear_mipmap, repeat_disable;
        uniform sampler2D toothed_colour : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D toothed_normal : filter_linear_mipmap_anisotropic, repeat_disable;
        uniform sampler2D toothed_rough : filter_linear_mipmap, repeat_disable;

        vec2 leaf_sheet(vec2 blade,float key){
            float s=blade.x;
            float t=clamp(blade.y,0.,1.);
            float swell=max(0.,4.*t*(1.-t));
            vec2 uv;
            if(key<.5){
                uv=vec2(671.-391.*t,142.-10.*t+18.*swell+s*(34.+69.*swell));
            }else if(key<1.5){
                uv=vec2(615.-403.*t,641.+59.*t-10.*swell+s*(32.+64.*swell));
            }else if(key<2.5){
                uv=vec2(839.+127.*t,864.+12.*t-5.*swell+s*(14.+36.*swell));
            }else{
                uv=vec2(212.-130.*t,394.+32.*t-9.*swell+s*(11.+36.*swell));
            }
            return uv/1024.;
        }
        // The photos provide optical density rather than a fixed green tint.
        // Preserve the simulation's pigment, chlorosis, blight and autumn colours.
        void leaf_tissue(vec2 blade,float key,vec3 pos,float facing,float amount,
                         inout vec3 normal,inout vec3 pigment,out float wax,out float thickness){
            vec2 map=leaf_sheet(blade,key);
            vec3 cell;
            vec2 facets;
            float grain;
            if(key<1.5){
                cell=texture(broad_colour,map).rgb;
                facets=texture(broad_normal,map).rg;
                grain=texture(broad_rough,map).r;
            }else{
                cell=texture(toothed_colour,map).rgb;
                facets=texture(toothed_normal,map).rg;
                grain=texture(toothed_rough,map).r;
            }
            // Normalize to measured mids of the two scans. Suppress atlas bleed
            // as an entire leaf collapses into the last few mip texels.
            float scale=1.-smoothstep(.078,.38,max(fwidth(blade.x),fwidth(blade.y)));
            float visible=amount*scale;
            vec3 dye=cell/(key<1.5?vec3(.269,.308,.137):vec3(.241,.302,.138));
            float fibre=clamp(dot(dye,vec3(.28,.62,.1)),.52,1.53);
            vec3 variation=mix(vec3(fibre),clamp(dye,vec3(.56),vec3(1.48)),.39);
            pigment*=mix(vec3(1.),variation,visible*.91);
            vec2 gradient=facets*2.-1.;
            gradient.y=-gradient.y;
            normal=surface_normal(pos,normal,map,gradient,facing*visible*1.03);
            wax=visible*clamp(grain-.56,-.27,.28);
            thickness=visible*(1.-fibre);
        }

        """;  // ↳ Ergänzt das Feld Code
}  // ↳ Ende von LeafPrint
