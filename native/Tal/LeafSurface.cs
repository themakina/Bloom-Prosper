using Bloom;  // ↳ Importiert Bloom
using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// Diagnostic inputs are read from the same ledger as the water book. They
// affect leaf tissue only, never the number, grade or availability of goods.
[Flags]  // ↳ Definiert die Aufzählung LeafState
internal enum LeafState { Healthy=0, Dry=1, Saline=2, Hungry=4, Cold=8, Exposed=16, Pods=32, Seed=64, Glass=128, Individuals=256 }  // ↳ Ergänzt die Deklaration von LeafState

public static partial class Crops  // ↳ Definiert die Klasse Crops
{  // ↳ Beginn von Crops
    internal static LeafState Condition(Valley v,Tile bed,bool sheltered)  // ↳ Definiert Condition mit Rückgabetyp LeafState
    {  // ↳ Beginn von Condition
        if(bed.Crop.Length==0)return LeafState.Healthy;  // ↳ Liefert LeafState.Healthy, falls bed.Crop.Length==0
        var state=sheltered?LeafState.Glass:LeafState.Healthy;  // ↳ Initialisiert state mit je nach sheltered entweder LeafState.Glass oder LeafState.Healthy
        if(v.History(bed)?.Shoots!=null)state|=LeafState.Individuals;  // ↳ Aktualisiert state über |= mit LeafState.Individuals, falls v.History(bed)?.Shoots!=null
        if(!bed.Ready&&!v.Game.Wet(bed))state|=LeafState.Dry;  // ↳ Aktualisiert state über |= mit LeafState.Dry, falls !bed.Ready&&!v.Game.Wet(bed)
        if(v.F.Options.Nutrients&&bed.Soil.Deficit)state|=LeafState.Hungry;  // ↳ Aktualisiert state über |= mit LeafState.Hungry, falls v.F.Options.Nutrients&&bed.Soil.Deficit
        if(v.Diary.SiteEffects){  // ↳ Führt den Zweig aus, wenn v.Diary.SiteEffects
            if(!bed.Ready&&v.S.Water.Quality is {} w&&WaterValues.CropLimit(bed.Crop) is {} limit&&w.SoilEc(bed.Id)>limit)  // ↳ Aktualisiert state über |= mit LeafState.Saline, falls !bed.Ready&&v.S.Water.Quality is {}…
                state|=LeafState.Saline;  // ↳ Aktualisiert state über |= mit LeafState.Saline
            if(bed.Exposure>=2)state|=LeafState.Exposed;  // ↳ Aktualisiert state über |= mit LeafState.Exposed, falls bed.Exposure>=2
            var botany=Valley.Atlas.Profiles[bed.Crop];  // ↳ Initialisiert botany mit Valley.Atlas.Profiles[bed.Crop]
            if(bed.Exposure>0&&!sheltered&&v.F.Season==3&&botany.Added&&botany.Climate=="warm")  // ↳ Aktualisiert state über |= mit LeafState.Cold, falls bed.Exposure>0&&!sheltered&&v.F.Season=…
                state|=LeafState.Cold;  // ↳ Aktualisiert state über |= mit LeafState.Cold
        }  // ↳ Ende von Bedingung v.Diary.SiteEffects
        if(bed.Ripening!=0)state|=bed.Ripening==1?LeafState.Pods:LeafState.Seed;  // ↳ Aktualisiert state über |= mit bed.Ripening==1?LeafState…, falls bed.Ripening!=0
        return state;  // ↳ Liefert state
    }  // ↳ Ende von Condition

    static readonly Dictionary<LeafState,ShaderMaterial> styles=[];  // ↳ Initialisiert styles mit []
    static Shader? lamina,individual;  // ↳ Legt lamina, individual vom Typ Shader? an
    static Vector4 air=new(.48f,0,0,0);  // ↳ Initialisiert air mit eine neue Instanz mit (.48f,0,0,0)
    static Material Leaves()=>Surface(LeafState.Healthy);  // ↳ Leaves liefert Surface(LeafState.Healthy)
    static ShaderMaterial Surface(LeafState state)  // ↳ Definiert Surface mit Rückgabetyp ShaderMaterial
    {  // ↳ Beginn von Surface
        if(styles.TryGetValue(state,out var cached))return cached;  // ↳ Liefert cached, falls styles.TryGetValue(state,out var cached)
        float Bit(LeafState flag)=>(state&flag)==0?0:1;  // ↳ Definiert die lokale Funktion Bit
        bool tracked=state.HasFlag(LeafState.Individuals);  // ↳ Initialisiert tracked mit state.HasFlag(LeafState.Individuals)
        var shader=tracked  // ↳ Initialisiert shader mit je nach tracked entweder individual??=new… oder lamina??=new…
            ?individual??=new Shader{Code=LeafCode.Replace("shader_type spatial;","shader_type spatial;\n#define INDIVIDUAL\n")}  // ↳ Ergänzt den Wert für shader
            :lamina??=new Shader{Code=LeafCode};  // ↳ Ergänzt den Wert für shader
        var finish=new ShaderMaterial{Shader=shader};  // ↳ Initialisiert finish mit ein neues Objekt vom Typ ShaderMaterial
        if(tracked)finish.SetShaderParameter("members",PlantSignals.Members());  // ↳ Ruft finish.SetShaderParameter auf, falls tracked
        WindField.Bind(finish);  // ↳ Ruft WindField.Bind mit finish auf
        LeafPrint.Bind(finish);  // ↳ Ruft LeafPrint.Bind mit finish auf
        finish.SetShaderParameter("vascular",Venation.Atlas());  // ↳ Ruft finish.SetShaderParameter auf
        finish.SetShaderParameter("signs",PlantSignals.Sheet());  // ↳ Ruft finish.SetShaderParameter auf
        finish.SetShaderParameter("dry_salt_food_cold",new Vector4(Bit(LeafState.Dry),Bit(LeafState.Saline),  // ↳ Ruft finish.SetShaderParameter auf
            Bit(LeafState.Hungry),Bit(LeafState.Cold)));  // ↳ Übergibt Bit(LeafState.Hungry)
        finish.SetShaderParameter("damage_seed_shelter",new Vector3(Bit(LeafState.Exposed),  // ↳ Ruft finish.SetShaderParameter auf
            .45f*Bit(LeafState.Pods)+Bit(LeafState.Seed),Bit(LeafState.Glass)));  // ↳ Übergibt .45f*Bit(LeafState.Pods)+Bit(LeafState…
        finish.SetShaderParameter("air",air);  // ↳ Ruft finish.SetShaderParameter auf
        styles.Add(state,finish);  // ↳ Ergänzt state in styles
        return finish;  // ↳ Liefert finish
    }  // ↳ Ende von Surface

    // One update per weather step for each shared material. No per-plant tick.
    internal static void Breeze(Vector4 next)  // ↳ Definiert die Aktion Breeze
    {  // ↳ Beginn von Breeze
        if(air==next)return;  // ↳ Beendet den Aufruf, falls air==next
        air=next;  // ↳ Setzt air auf next
        foreach(var material in styles.Values)material.SetShaderParameter("air",air);  // ↳ Verarbeitet jedes material aus styles.Values
        OrchardTree.Breeze(air);  // ↳ Ruft OrchardTree.Breeze mit air auf
    }  // ↳ Ende von Breeze

    internal static void Dress(MeshInstance3D plant,LeafState state)  // ↳ Definiert die Aktion Dress
    {  // ↳ Beginn von Dress
        var mat=Surface(state);  // ↳ Initialisiert mat mit Surface(state)
        if(plant.MaterialOverride!=mat)plant.MaterialOverride=mat;  // ↳ Setzt plant.MaterialOverride auf mat, falls plant.MaterialOverride!=mat
    }  // ↳ Ende von Dress

    // UV = transverse distance to midrib, longitudinal position.
    // UV2 = organ kind and flexibility. All geometry is opaque and two-sided.
    const string LeafCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        global uniform vec4 bp_air;
        """+WindField.Code+"\n"+FruitFinish.Water+"\n"+SurfaceSet.Detail+"\n"+LeafPrint.Code+"""
        uniform sampler2D vascular : filter_linear_mipmap_anisotropic, repeat_disable;
        varying flat vec2 bank;
        varying flat float sheet_id;
        varying float overhead;
        varying float chlorosis;
        uniform sampler2D signs : filter_nearest,repeat_disable;
        #ifdef INDIVIDUAL
        uniform sampler2D members : filter_nearest,repeat_disable;
        varying flat float decay;
        #endif
        varying flat vec4 wounds;
        varying flat vec4 spots;
        varying flat vec4 health;
        uniform vec4 dry_salt_food_cold;
        uniform vec3 damage_seed_shelter;
        uniform vec4 air;
        varying vec3 pigment;
        varying float damp;
        varying float near_detail;
        varying vec3 local;
        // The same ridges as Crops.Topsoil, sampled under the lowest point
        // after the vine's per-plant yaw. Keep the heavy fruit out of the wind.
        float furrow(vec2 p,float form){
            float rim=.941+.015*sin(35.*p.y+6.*p.x)+.009*sin(29.*p.x-19.*p.y);
            float edge=clamp((rim-max(abs(p.x),abs(p.y)))*8.5,0.,1.);
            float ridge=.025*cos((p.x+.012*sin(p.y*6.+form))*14.28);
            float uneven=.009*sin(p.x*31.+p.y*13.+form)+.006*cos(p.y*39.-p.x*9.);
            return mix(max(.049,-.012+edge*(.113-ridge+uneven)),.061,smoothstep(.884,1.,max(abs(p.x),abs(p.y))));
        }
        void vertex(){
            // Rotate all organs around the plant's own root. Neither camera nor
            // stage contributes to this angle. This also rotates the fruit's lever.
            float origin_phase=dot(MODEL_MATRIX[3].xz,vec2(4.32,7.67))+COLOR.a*422.;
            float layout_id=floor(fract(origin_phase*.726)*4.);
            sheet_id=round(CUSTOM2.r*255.)-1.;
            overhead=CUSTOM2.g;
            bank=vec2(mod(layout_id,2.),floor(layout_id*.5));
            chlorosis=0.;
            float yaw=.72*sin(origin_phase+dot(CUSTOM0.xy,vec2(6.7,9.3)));
            vec2 axis=vec2(cos(yaw),sin(yaw));
            mat2 turn=mat2(axis,vec2(-axis.y,axis.x));
            VERTEX.xz=CUSTOM0.xy+turn*(VERTEX.xz-CUSTOM0.xy);
            NORMAL.xz=turn*NORMAL.xz;
            local=VERTEX;
            vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            vec4 zone=surroundings(world.xz);
            ivec2 root=clamp(ivec2(floor(MODEL_MATRIX[3].xz+36.0001)),ivec2(0),ivec2(71));
            bool field_plot=COLOR.a>.5&&COLOR.a<.75;
            if(field_plot)root=ivec2(round(CUSTOM3.xy*255.));
            health=texelFetch(signs,root,0);
            spots=texelFetch(signs,root+ivec2(0,72),0);
            wounds=texelFetch(signs,root+ivec2(0,144),0);
            vec4 growth=texelFetch(signs,root+ivec2(0,216),0);
            float leaf=1.-step(.4,abs(UV2.x-1.));
            // Rotate the whole petiole about its node rather than shortening it.
            // Fruit trusses and the main stem are outside these hinge ranges.
            if(CUSTOM1.z>.01&&CUSTOM1.z<.92&&health.x>.001){
                vec2 lever=(CUSTOM1.xy*255.-vec2(128.))*.00625;
                float az=(CUSTOM1.w-.5)*6.2831853;
                vec2 outwards=turn*vec2(cos(az),sin(az));
                float a=CUSTOM1.z*.5*health.x;
                float sn=sin(a),cs=cos(a)-1.;
                mat2 drop=mat2(vec2(cs,-sn),vec2(sn,cs));
                vec2 shift=drop*lever;
                VERTEX.xz+=outwards*shift.x;
                VERTEX.y+=shift.y;
                vec2 tilt=drop*vec2(dot(NORMAL.xz,outwards),NORMAL.y);
                NORMAL.xz+=outwards*tilt.x;
                NORMAL.y+=tilt.y;
            }
            float height=max(0.,VERTEX.y-.112);
            #ifdef INDIVIDUAL
            int specimen=max(0,int(floor(COLOR.a*255.+.5))-1);
            ivec2 block_cell=root;
            if(field_plot){
                block_cell=ivec2(round(CUSTOM3.zw*255.));
                specimen-=128;
            }
            ivec2 cell=block_cell*ivec2(7,6)+ivec2(specimen%7,specimen/7);
            vec4 plant=texelFetch(members,cell,0)*2.55;
            decay=plant.a;
            if(plant.x>.01){
                health.yz=plant.yz;
                wounds.z=max(wounds.z,step(.001,decay)*(.71+.29*decay));
                VERTEX.y-=height*(1.-plant.x*(1.-.93*decay));
                height=max(0.,VERTEX.y-.112);
            }
            #endif
            float flex=UV2.y;
            float shelter=1.-damage_seed_shelter.z;
            // Every species swings with its own period, comes to rest in its
            // own time and lets its leaves play more or less freely. Geometry
            // without these readings keeps a common habit.
            float known=step(.001,CUSTOM2.b);
            float temper=floor(CUSTOM2.a*255.+.5);
            float beat=mix(.7,CUSTOM2.b*4.,known)*(1.+.09*sin(origin_phase*1.7));
            float spring=mix(.5,floor(temper/16.)/15.,known);
            float foliage=mix(.6,mod(temper,16.)/15.,known);
            // The tip answers later than the base, a slow stalk later than a quick blade.
            float lag=clamp(.03+height*.12*beat,.012,.45);
            float flutter=sin(bp_wind.w*3.59*(.7+.6*foliage)+dot(world.xz,vec2(1.61,1.03))+height*1.5);
            vec2 heading;
            vec3 gust;
            vec2 flow=breeze_front(world,lag,zone.r,heading,gust);
            // Once the crest has passed, the shoot swings back through its rest.
            flow-=heading*rebound(gust,beat,beat*(.6+2.6*spring))*spring*gust.x*.34;
            float lively=(.4+foliage)*clamp(.35+.65*gust.x,0.,1.6);
            vec2 flexion=flow*height*flex*shelter*(1.-.21*air.y);
            vec2 push=(vec2(.36,.67)+flow*.13)*zone.g*min(.151,height*.28);
            VERTEX+=transpose(mat3(MODEL_MATRIX))*vec3(flexion.x+push.x,0.,flexion.y+push.y);
            VERTEX.y-=zone.g*min(.09,height*.16);
            damp=max(air.y*shelter,growth.x*(.41+.35*growth.z)*(1.-bp_light.w*.36));
            // The same plant keeps its own phase while swaying.
            flutter+=.63*sin(bp_wind.w*5.17*(.7+.6*foliage)+origin_phase+local.z*17.26+local.y*13.);
            flutter*=lively;
            float unfold=1.-smoothstep(.1,.88,growth.y);
            // Keep the entire leaf attached at UV.y = 0, even when it droops.
            float character=sin(origin_phase+local.y*.28);
            float taper=smoothstep(.0,.14,UV.y)*(1.-smoothstep(.85,1.,UV.y));
            float lateral=sin(origin_phase+dot(local.xz-CUSTOM0.xy,vec2(4.13,7.)))+.45*cos(local.y*9.+origin_phase);
            VERTEX.xz+=leaf*UV.y*(local.xz-CUSTOM0.xy)*(.062*lateral+.028*flutter*shelter*air.x);
            VERTEX.y+=leaf*taper*abs(UV.x)*UV.y*.006*lateral;
            VERTEX.y+=leaf*UV.y*UV.y*(.017*character+.008*taper*UV.x*cos(origin_phase));
            VERTEX.y+=leaf*(taper*abs(UV.x)*.013+.011)*UV.y*unfold;
            VERTEX.y-=leaf*UV.y*UV.y*(.008*damp+.012*(1.-growth.z));
            VERTEX.xz+=leaf*UV.y*vec2(sin(origin_phase),cos(origin_phase))*.007*unfold;
            vec4 stress=dry_salt_food_cold;
            float wilt=max(max(.27*stress.x,health.x),max(.57*health.y,.52*damage_seed_shelter.x));
            float live=1.-.73*wounds.z;
            float age=1.-smoothstep(.13,.78,height);
            VERTEX.y-=height*(.27*health.w+.38*wounds.z+.17*wounds.w);
            // A long-term change in stem orientation uses the daily light samples.
            vec3 lean=transpose(mat3(MODEL_MATRIX))*vec3(spots.z-.502,0.,spots.w-.502);
            VERTEX+=lean*height*.35;
            // A storm lays the shoot over about its root, along the air that
            // pushed it. Each plant of the bed goes down a little differently
            // and comes to rest on the soil, not in it.
            float laid=length(lean.xz)*2.;
            float tip=laid*.6*wounds.w*(.78+.44*fract(sin(origin_phase*12.9898)*43758.5453));
            if(tip>.002){
                vec2 way=lean.xz/max(length(lean.xz),.0001);
                float reach=dot(VERTEX.xz-CUSTOM0.xy,way);
                float rise=VERTEX.y-.112;
                float rest=min(VERTEX.y,.125);
                float sn=sin(tip),cs=cos(tip);
                VERTEX.xz+=way*(reach*cs+rise*sn-reach);
                VERTEX.y=max(rest,.112+rise*cs-reach*sn);
                float across=dot(NORMAL.xz,way),upright=NORMAL.y;
                NORMAL.xz+=way*(across*cs+upright*sn-across);
                NORMAL.y=upright*cs-across*sn;
            }
            VERTEX.xz+=vec2(-.043,.083)*height*wounds.w*(1.-smoothstep(.4,.7,laid));
            VERTEX.y+=leaf*taper*UV.y*abs(UV.x)*abs(UV.x)*(.019*wilt+.011*health.z);
            VERTEX.y-=leaf*UV.y*(.04*wounds.z+.031*health.z*age);
            VERTEX.y-=height*(wilt*.063+stress.w*.055);
            VERTEX.y+=leaf*UV.y*UV.y*(.006*flutter*air.x*shelter-.044*wilt-.011*stress.y);
            if(leaf>.5)VERTEX.y=max(VERTEX.y,min(local.y,.124)*UV.y);
            float light=smoothstep(.08,.38,VERTEX.y);
            float response=clamp(bp_light.w*(1.-air.y*.43),.07,1.);
            VERTEX.y-=leaf*UV.y*UV.y*damp*.013;
            float blush=0.;
            if(abs(UV2.x-2.)<.35||abs(UV2.x-5.)<.35){
                float arm=UV2.x-floor(UV2.x+.5);
                float shrink=.49*health.w+.19*wounds.z+.21*(1.-smoothstep(.55,1.,growth.y));
                vec2 lever=turn*UV;
                vec4 crop=texelFetch(signs,root+ivec2(0,288),0);
                if(crop.b>.01){
                    // Skin, calyx and seeds share this exact stem socket.
                    vec3 socket=local-vec3(lever.x,arm,lever.y);
                    float order=.5+.5*sin(dot(socket,vec3(23.,31.,19.))+origin_phase);
                    float poor=crop.r*smoothstep(.04,.69,order);
                    float set_size=(.5-crop.g)*.19;
                    shrink=clamp(shrink+set_size+poor*.69,-.08,.87);
                    blush=smoothstep(.54,1.,growth.y)*(.11+.16*(1.-order))*(1.-poor);
                    blush*=crop.a>.5?1.:.28;
                }
                VERTEX-=vec3(lever.x,arm,lever.y)*shrink;
                VERTEX.xz-=flow*arm*.053*shelter;
                VERTEX.y+=arm*(.026+.051*damp)*(1.-health.w);
            }
            if(abs(UV2.x-4.)<.35){
                float closed=1.-smoothstep(.14,.59+flex*2.,response);
                closed=min(1.,closed+.24*damp);
                VERTEX.xz-=turn*UV*closed*.44;
                VERTEX.y+=length(UV)*(.59*closed-.18*damp);
            }
            VERTEX.xz+=bp_light.xz*(.007*height*response);
            // The swollen shoulder is part of the buried root, never a fruit
            // on a flexible stalk. Its petioles bend around the crown above it.
            if(abs(UV2.x-6.)<.35||abs(UV2.x-8.)<.35)VERTEX=local;
            if(abs(UV2.x-9.)<.35)VERTEX=mix(local,VERTEX,UV.x);
            if(CUSTOM1.z>.93&&CUSTOM1.z<.96){
                float form=floor(CUSTOM1.z*255.+.5)-240.;
                vec2 offset=(CUSTOM1.xy*255.-vec2(128.))*.00625;
                float floor_y=furrow(CUSTOM0.xy+turn*offset,form);
                float bottom=CUSTOM1.w*.255-.062;
                VERTEX=local+vec3(0.,max(.0,floor_y)-bottom-.008,0.);
            }
            float tint=.5+.5*sin(dot(MODEL_MATRIX[3].xz,vec2(2.39,1.13))+local.z*5.+local.x*3.);
            vec3 c=COLOR.rgb;
            if(blush>.0&&abs(UV2.x-2.)<.35)c=mix(c,vec3(.817,.188,.072),blush);
            if(leaf>.5||abs(UV2.x-7.)<.35){
                c*=vec3(.96+.12*tint,1.015+.05*tint,1.035-.07*tint);
                // Nutrient shortage starts between the veins of the older blades.
                float hunger=clamp(stress.z*.51+damage_seed_shelter.x*.17+.31*(1.-smoothstep(.02,.38,growth.w)),0.,1.);
                float basal=1.-smoothstep(.07,.34,height);
                chlorosis=hunger*(.12+.55*basal+.16*abs(UV.x)+.13*tint);
                c=mix(c,vec3(.69,.69,.206),chlorosis*.27);
                c=mix(c,vec3(.34,.265,.315),max(wounds.y,stress.w)*(.22+.46*abs(UV.x)));
                c=mix(c,vec3(.57,.416,.184),min(.87,.115*health.y+.49*age*health.z));
                c*=vec3(1.+.14*wilt,1.-.085*wilt,1.-.1*wilt);
                c=mix(c,vec3(.667,.532,.283),damage_seed_shelter.y*.48);
            }
            if(abs(UV2.x-3.)<.4)c=mix(c,vec3(.855,.699,.32),damage_seed_shelter.y*.88);
            float herb=step(c.r*.95,c.g)*step(c.b*.96,c.g);
            c=mix(vec3(.43,.312,.159)*(.63+light*.5),c,live);
            vec3 green=mix(c,vec3(c.r*.804,c.g*.937,c.b*.834),herb);
            vec3 soft=green*(.664+.224*light)*(1.-.064*damp);
            pigment=mix(soft,c*(.76+.153*light),float(abs(UV2.x-2.)<.4));
            if(UV2.x>7.5)pigment=COLOR.rgb*(.86+.13*light)*(1.-.16*damp);
            near_detail=detail_weight(distance(world,MAIN_CAM_INV_VIEW_MATRIX[3].xyz));
        }
        void fragment(){
            #ifdef INDIVIDUAL
            if(decay>.994&&UV2.x<7.5)discard;
            #endif
            vec3 c=pigment;
            bool leaf=abs(UV2.x-1.)<.4;
            bool skin=abs(UV2.x-2.)<.4;
            float rim=abs(UV.x);
            float width=max(.021,fwidth(UV.x));
            float spine=1.-smoothstep(0.,width+.025*(1.-UV.y),rim);
            if(!FRONT_FACING)NORMAL=-NORMAL;
            float translucent=0.;
            float wax=0.;
            float thickness=0.;
            if(leaf){
                // Subdivide the edge below the last geometric fold. Fade out
                // the teeth as their projected size approaches a pixel.
                float scallop=.5+.24*sin(UV.y*107.+bank.x*3.+UV.x*5.)+.26*sin(UV.y*192.+UV.x*7.+bank.y);
                if(rim>1.-.088*scallop*near_detail*(1.-smoothstep(.024,.135,width)))discard;
                float curve=UV.y+(.003+.005*rim)*sin(13.*UV.x+21.*UV.y)*rim;
                vec2 blade=vec2(UV.x*.49+.5,.01+curve*.977);
                vec4 channels=texture(vascular,(blade+bank)*.5);
                float cell=channels.a-.5;
                float ribbed=max(spine*.72,channels.r);
                float veins=ribbed*near_detail;
                float between=clamp(1.-ribbed+.31*cell,0.,1.);
                c=mix(c,vec3(.687,.63,.123),chlorosis*between*(.095+.35*smoothstep(.43,.99,rim+.17*cell)));
                c=mix(c,vec3(.748,.788,.464),veins*(FRONT_FACING?.42:.53));
                c+=vec3(.043,.058,.031)*spine+near_detail*vec3(.095,.136,.049)*cell;
                float old=1.-smoothstep(.08,.75,local.y);
                float scorch=max(wounds.x,max(dry_salt_food_cold.y,health.z*old));
                c=mix(c,vec3(.58,.312,.108),scorch*(.23+.6*old*old)*smoothstep(.71,.974,rim+.257*cell));
                if(max(spots.x,spots.y)>.05||health.z>.38||wounds.z>.21){
                    vec2 tile=UV*vec2(4.7,7.2)+vec2(.23,.38);
                    vec2 index=floor(tile);
                    float seed=fract(sin(dot(index,vec2(19.31,11.82)))*197.171);
                    float hole=length(fract(tile)-vec2(.33+.29*seed,.43+.19*sin(seed*19.)));
                    float bite=(.049+.38*spots.x)*step(seed,spots.x*1.23)*step(.28,rim);
                    if(hole<bite||wounds.z+old*health.z+seed*.09>1.42&&UV.y>.31)discard;
                    c=mix(c,vec3(.31,.175,.064),step(hole,bite+.053)*step(.01,bite));
                    float dust=1.-smoothstep(.05,.45,hole+.18*sin(49.*UV.y)*cos(61.*UV.x));
                    c=mix(c,vec3(.893,.872,.824),dust*step(seed,spots.y*1.29)*.91);
                }
                float lace=abs(sin(UV.y*42.+UV.x*6.));
                c+=.024*pow(rim,5.)*lace*near_detail;
                vec2 slope=(channels.gb*2.-1.)*(FRONT_FACING?1.:-1.);
                slope+=.16*vec2(sin(curve*52.+UV.x*21.),sin(curve*71.+UV.x*13.))*abs(UV.x);
                NORMAL=surface_normal(VERTEX,NORMAL,blade,slope,near_detail*.49);
                if(sheet_id>=0.&&near_detail>.003)
                    leaf_tissue(UV,sheet_id,VERTEX,FRONT_FACING?1.:-1.,near_detail,NORMAL,c,wax,thickness);
                float back=max(0.,dot(-NORMAL,mat3(VIEW_MATRIX)*bp_light.xyz));
                float transmission=(1.-ribbed*.77)*(1.-.53*overhead);
                translucent=(.081+.367*transmission)*(1.+back*1.39*bp_light.w)*(1.-thickness*.42);
                c*=vec3(1.048,.993,.988);
                c+=vec3(.115,.073,.012)*back*transmission*bp_light.w;
                c+=vec3(.071,.077,.028)*back*(1.-spine)*bp_light.w;
                if(!FRONT_FACING)c=mix(c,vec3(.417,.627,.253),.165);
            }else if(abs(UV2.x-7.)<.35){
                translucent=.21;
                c+=vec3(.039,.062,.009)*spine*near_detail;
            }else if(abs(UV2.x-6.)<.35){
                float band=sin(49.*UV.y+3.*sin(4.2*UV.x));
                float dirt=1.-smoothstep(.33,.63,UV.y+.037*band+.061*sin(31.*UV.x+UV.y*23.));
                c*=1.-near_detail*.093*smoothstep(.72,1.,band);
                c=mix(c,vec3(.212,.146,.083),dirt*.79);
            }else if(UV2.x>7.5){
                float fibres=sin(dot(local.xz,vec2(649.,533.))+local.y*18.);
                c*=1.+.091*near_detail*fibres;
            }else if(skin){
                float fleck=sin(local.x*539.+local.z*172.)*cos(local.y*421.+local.x*156.);
                c*=1.+.051*near_detail*fleck;
            }
            float glint=pow(1.-clamp(abs(dot(NORMAL,VIEW)),0.,1.),3.);
            c+=glint*vec3(.05,.074,.032)*float(leaf);
            float gloss=wax*.76+(skin?.449:leaf?.576:abs(UV2.x-6.)<.35?.586:.79)-damp*.135;
            float wet=max(dew_amount()*(1.-damage_seed_shelter.z),damp);
            if(near_detail>.04&&wet>.02&&(leaf||skin)){
                vec3 skyward=VIEW_MATRIX[1].xyz;
                float upwards=clamp(dot(NORMAL,skyward),0.,1.);
                c+=near_detail*dew(local,wet*upwards,NORMAL,VIEW,mat3(VIEW_MATRIX)*bp_light.xyz,gloss);
            }
            float snow=max(air.w,bp_air.z*.47)*(1.-damage_seed_shelter.z)*smoothstep(.44,.91,dot(NORMAL,VIEW_MATRIX[1].xyz));
            c=mix(c,vec3(.84,.89,.94),snow*.83);
            // Thin tissue transmits warm light on the sun-facing rim. Thick,
        // smooth skins reflect a compact window of sky between the leaves.
        float clear=bp_light.w*(1.-bp_weather.w);
        vec3 sun=mat3(VIEW_MATRIX)*bp_light.xyz;
        float up_light=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
        if(leaf){
            c*=mix(vec3(.77,.84,.708),vec3(1.11,1.14,.904),smoothstep(.0,.86,UV.y));
            c+=vec3(.13,.135,.022)*clear*up_light*smoothstep(.35,.91,abs(UV.x));
        }else if(skin){
            c*=vec3(1.105,.986,.886);
            vec3 sky=reflect(-VIEW,NORMAL);
            float highlight=pow(max(0.,dot(sky,sun)),54.);
            float wax_rim=pow(max(0.,dot(sky,VIEW_MATRIX[1].xyz)),6.);
            c+=clear*vec3(1.,.877,.593)*(.314*highlight+.129*wax_rim);
            gloss=min(gloss,.412-.097*wet);
        }
        c*=mix(vec3(1.),vec3(.794,.852,.782),overhead);
            // A thin warm edge transmits light without bleaching the leaf face.
            float lit_margin=pow(1.-clamp(abs(dot(VIEW,NORMAL)),0.,1.),3.);
            float transmission_sun=bp_light.w*(1.-bp_weather.w)*lit_margin;
            if(leaf)c+=vec3(.108,.129,.027)*transmission_sun;
            ALBEDO=OUTPUT_IS_SRGB?max(c,vec3(0.)):pow(max(c,vec3(0.)),vec3(2.2));
            BACKLIGHT=ALBEDO*translucent;
            // Diffuse sky and ground return through a glazed shelter.
            // Retain shadows at leaf junctions and inside a dense head.
            float sky_side=clamp(.5+.5*dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
            float glazed=damage_seed_shelter.z*(.174+.091*sky_side+(skin?.206:0.));
            float bounce=(1.-sky_side)*(.074-.041*bp_weather.x);
            vec3 reflected=mix(vec3(.94,.772,.518),vec3(.796,.883,1.),sky_side);
            EMISSION=ALBEDO*reflected*(bounce+glazed)*(1.-.75*overhead)*bp_light.w;
            AO=(1.-overhead*.47)*(leaf?mix(.69,1.,smoothstep(.012,.43,UV.y)):1.);
            ROUGHNESS=gloss;
            SPECULAR=(skin?.37:.143)+.16*wet;
        }
        """;  // ↳ Ergänzt das Feld LeafCode
}  // ↳ Ende von Crops
