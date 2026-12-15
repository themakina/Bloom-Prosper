using Bloom;
using Godot;

namespace Tal;

// Diagnostic inputs are read from the same ledger as the water book. They
// affect leaf tissue only, never the number, grade or availability of goods.
[Flags]
internal enum LeafState { Healthy=0, Dry=1, Saline=2, Hungry=4, Cold=8, Exposed=16, Pods=32, Seed=64, Glass=128 }

public static partial class Crops
{
    internal static LeafState Condition(Valley v,Tile bed,bool sheltered)
    {
        if(bed.Crop.Length==0)return LeafState.Healthy;
        var state=sheltered?LeafState.Glass:LeafState.Healthy;
        if(!bed.Ready&&!v.Game.Wet(bed))state|=LeafState.Dry;
        if(v.F.Options.Nutrients&&bed.Soil.Deficit)state|=LeafState.Hungry;
        if(v.Diary.SiteEffects){
            if(!bed.Ready&&v.S.Water.Quality is {} w&&WaterValues.CropLimit(bed.Crop) is {} limit&&w.SoilEc(bed.Id)>limit)
                state|=LeafState.Saline;
            if(bed.Exposure>=2)state|=LeafState.Exposed;
            var botany=Valley.Atlas.Profiles[bed.Crop];
            if(bed.Exposure>0&&!sheltered&&v.F.Season==3&&botany.Added&&botany.Climate=="warm")
                state|=LeafState.Cold;
        }
        if(bed.Ripening!=0)state|=bed.Ripening==1?LeafState.Pods:LeafState.Seed;
        return state;
    }

    static readonly Dictionary<LeafState,ShaderMaterial> styles=[];
    static Shader? lamina;
    static Vector4 air=new(.48f,0,0,0);
    static Material Leaves()=>Surface(LeafState.Healthy);
    static ShaderMaterial Surface(LeafState state)
    {
        if(styles.TryGetValue(state,out var cached))return cached;
        float Bit(LeafState flag)=>(state&flag)==0?0:1;
        var finish=new ShaderMaterial{Shader=lamina??=new Shader{Code=LeafCode}};
        WindField.Bind(finish);
        finish.SetShaderParameter("dry_salt_food_cold",new Vector4(Bit(LeafState.Dry),Bit(LeafState.Saline),
            Bit(LeafState.Hungry),Bit(LeafState.Cold)));
        finish.SetShaderParameter("damage_seed_shelter",new Vector3(Bit(LeafState.Exposed),
            .45f*Bit(LeafState.Pods)+Bit(LeafState.Seed),Bit(LeafState.Glass)));
        finish.SetShaderParameter("air",air);
        styles.Add(state,finish);
        return finish;
    }

    // One update per weather step for each shared material. No per-plant tick.
    internal static void Breeze(Vector4 next)
    {
        if(air==next)return;
        air=next;
        foreach(var material in styles.Values)material.SetShaderParameter("air",air);
        OrchardTree.Breeze(air);
    }

    internal static void Dress(MeshInstance3D plant,LeafState state)
    {
        var mat=Surface(state);
        if(plant.MaterialOverride!=mat)plant.MaterialOverride=mat;
    }

    // UV = transverse distance to midrib, longitudinal position.
    // UV2 = organ kind and flexibility. All geometry is opaque and two-sided.
    const string LeafCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        """+WindField.Code+"""
        uniform vec4 dry_salt_food_cold;
        uniform vec3 damage_seed_shelter;
        uniform vec4 air;
        varying vec3 pigment;
        varying float damp;
        varying float near_detail;
        varying vec3 local;
        void vertex(){
            local=VERTEX;
            vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            vec4 zone=surroundings(world.xz);
            float leaf=1.-step(.4,abs(UV2.x-1.));
            float height=max(0.,VERTEX.y-.112);
            float flex=UV2.y;
            float shelter=1.-damage_seed_shelter.z;
            float lag=clamp(.034+height*(.29-flex*4.),.012,.41);
            float flutter=sin(bp_wind.w*3.59+dot(world.xz,vec2(1.61,1.03))+height*1.5);
            vec2 flow=breeze(world,lag,zone.r);
            vec2 flexion=flow*height*flex*shelter;
            vec2 push=(vec2(.36,.67)+flow*.13)*zone.g*min(.151,height*.28);
            VERTEX+=transpose(mat3(MODEL_MATRIX))*vec3(flexion.x+push.x,0.,flexion.y+push.y);
            VERTEX.y-=zone.g*min(.09,height*.16);
            damp=air.y*shelter;
            vec4 stress=dry_salt_food_cold;
            float wilt=max(stress.x,.52*damage_seed_shelter.x);
            VERTEX.y-=height*(wilt*.063+stress.w*.055);
            VERTEX.y+=leaf*UV.y*UV.y*(.006*flutter*air.x*shelter-.026*wilt-.011*stress.y);
            float light=smoothstep(.08,.38,VERTEX.y);
            float response=clamp(bp_light.w*(1.-air.y*.43),.07,1.);
            VERTEX.y-=leaf*UV.y*UV.y*damp*.013;
            if(abs(UV2.x-2.)<.35)VERTEX.y-=height*(.02+.021*damp);
            if(abs(UV2.x-4.)<.35)VERTEX.y+=.016*(1.-response);
            VERTEX.xz+=bp_light.xz*(.007*height*response);
            float tint=.5+.5*sin(dot(MODEL_MATRIX[3].xz,vec2(2.39,1.13))+local.z*5.+local.x*3.);
            vec3 c=COLOR.rgb;
            if(leaf>.5){
                c*=vec3(.96+.12*tint,1.015+.05*tint,1.035-.07*tint);
                float hunger=clamp(stress.z*.6+damage_seed_shelter.x*.21,0.,1.);
                c=mix(c,vec3(.75,.683,.225),hunger*(1.-light*.48));
                c=mix(c,vec3(.34,.265,.315),stress.w*(.14+.35*abs(UV.x)));
                c*=vec3(1.+.14*wilt,1.-.085*wilt,1.-.1*wilt);
                c=mix(c,vec3(.667,.532,.283),damage_seed_shelter.y*.48);
            }
            if(abs(UV2.x-3.)<.4)c=mix(c,vec3(.855,.699,.32),damage_seed_shelter.y*.88);
            float herb=step(c.r*.95,c.g)*step(c.b*.96,c.g);
            vec3 green=mix(c,vec3(c.r*.79,c.g*.894,c.b*1.083),herb);
            vec3 soft=green*(.613+.242*light)*(1.-.064*damp);
            pigment=mix(soft,c*(.76+.153*light),float(abs(UV2.x-2.)<.4));
            near_detail=1.-smoothstep(4.,14.,distance(world,MAIN_CAM_INV_VIEW_MATRIX[3].xyz));
        }
        void fragment(){
            vec3 c=pigment;
            bool leaf=abs(UV2.x-1.)<.4;
            bool skin=abs(UV2.x-2.)<.4;
            float rim=abs(UV.x);
            float width=max(.021,fwidth(UV.x));
            float spine=1.-smoothstep(0.,width+.025*(1.-UV.y),rim);
            if(!FRONT_FACING)NORMAL=-NORMAL;
            float translucent=0.;
            if(leaf){
                float arc=UV.y*8.-rim*(1.71-.73*UV.y)-.49*rim*rim;
                float vein=abs(fract(arc)-.5);
                float secondary=(1.-smoothstep(.0,.046+width,vein))*(1.-rim*.66);
                float cell=sin(arc*6.283)*sin(20.*UV.x+arc*2.);
                c+=vec3(.042,.046,.021)*spine+near_detail*vec3(.029,.034,.015)*(secondary+.23*cell);
                c=mix(c,vec3(.58,.312,.108),dry_salt_food_cold.y*smoothstep(.61,.95,rim+.094*cell));
                float lace=abs(sin(UV.y*42.+UV.x*6.));
                c+=.024*pow(rim,5.)*lace*near_detail;
                float branch=sin(arc*6.283);
                vec3 branchSlope=normalize(vec3(.3,.7,.2));
                NORMAL=normalize(NORMAL+branchSlope*near_detail*(.106*branch+.079*cell));
                translucent=.118+.047*(1.-spine);
                if(!FRONT_FACING)c=mix(c,vec3(.437,.62,.31),.105);
            }else if(skin){
                float fleck=sin(local.x*539.+local.z*172.)*cos(local.y*421.+local.x*156.);
                c*=1.+.051*near_detail*fleck;
            }
            float glint=pow(1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.),3.);
            c+=glint*vec3(.05,.074,.032)*float(leaf);
            ALBEDO=OUTPUT_IS_SRGB?max(c,vec3(0.)):pow(max(c,vec3(0.)),vec3(2.2));
            BACKLIGHT=ALBEDO*translucent;
            ROUGHNESS=(skin?.47:leaf?.69:.79)-damp*.18;
            SPECULAR=(skin?.26:.14)+.13*damp;
        }
        """;
}
