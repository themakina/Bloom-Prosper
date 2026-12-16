using Godot;
namespace Tal;

public partial class WorldView
{
    // One transient wet edge on the existing furrow mesh. The simulation owns
    // moisture and the can. Only the completed dose changes the shared topcoat.
    int wetBed,wetBefore;
    float soakFrom=-1;
    internal int WetBed=>wetBed;
    internal int WetStart=>wetBefore;
    internal bool Applied=>soakFrom>=0;
    MeshInstance3D? wetGround;
    ShaderMaterial? film;
    internal Vector2 PourAt {get;private set;}
    internal float WetRadius {get;private set;}
    internal float WetOpacity {get;private set;}

    static ShaderMaterial MakeFilm(){
        var shader=new Shader{Code="""
            shader_type spatial;
            render_mode depth_draw_never, cull_disabled, specular_schlick_ggx;
            uniform sampler2D soil_colour : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_normal : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
            uniform sampler2D soil_rough : repeat_enable, filter_linear_mipmap;
            uniform vec4 pour;
            uniform float absorbed;
            uniform vec3 contact;
            varying vec3 local;
            void vertex(){
                local=VERTEX;
                VERTEX+=NORMAL*.00065;
            }
            void fragment(){
                vec2 d=local.xz-pour.xy;
                float coarse=texture(soil_rough,UV).r;
                float pores=texture(soil_rough,UV*3.1).r;
                // Water collects between ridges and spreads further along them.
                float radius=length(d*vec2(1.11,.86));
                float crest=clamp((local.y-.086)*10.,-.24,.4);
                float edge=radius+crest*.063+.115*(coarse-.53)+.057*(pores-.58);
                float radius_hit=distance(local.xz,contact.xy);
                float pooled=(1.-smoothstep(.02,.171,radius_hit))*step(.0001,contact.z);
                float ripple=pooled*max(0.,sin(radius_hit*118.-contact.z*96.+pores*3.));
                float wet=(1.-smoothstep(pour.z*.68,pour.z+.033,edge))*pour.w;
                float shine=clamp(.65+.25*pooled-crest-.38*absorbed,.04,1.);
                NORMAL_MAP=texture(soil_normal,UV).rgb;
                NORMAL_MAP_DEPTH=.79-.34*shine+.16*ripple;
                ALBEDO=texture(soil_colour,UV).rgb*vec3(.30,.34,.36)*clamp(COLOR.r,.25,1.);
                ROUGHNESS=clamp(coarse*.65+.26-.42*shine-.11*ripple,.10,.65);
                SPECULAR=.29+.21*shine+.36*ripple;
                ALPHA=wet*(.66+.16*pooled);
            }
            """};
        var layer=new ShaderMaterial{Shader=shader,RenderPriority=-3};
        SurfaceSet.Load("farm_soil").Bind(layer,"soil");
        return layer;
    }

    void ClearPour(){
        if(IsInstanceValid(wetGround))wetGround!.MaterialOverlay=null;
        wetGround=null;wetBed=0;soakFrom=-1;WetRadius=WetOpacity=0;
    }
    void ShowPour(Person actor,int id){
        if(wetBed!=0&&(wetBed!=id&&id!=0||!IsInstanceValid(wetGround)||
            !topsoils.TryGetValue(wetBed,out var old)||old.node!=wetGround))ClearPour();
        var hit=Vector3.Zero;
        if(id!=0&&actor.Dose>0&&actor.AppliedLitres>0&&topsoils.TryGetValue(id,out var cover)){
            // At the end the soil has taken up the dose. The final footprint
            // remains reconstructible when the stream is culled or after load.
            var point=Vector2.Zero;
            if(actor.Specks>0&&actor.Poured<1){
                var local=cover.node.ToLocal(actor.Impact);
                hit=new(local.X,local.Z,actor.Poured);
                point=new Vector2(hit.X,hit.Y)*(1-Mathf.SmoothStep(.49f,1,actor.Poured));
            }
            if(Math.Abs(point.X)>.98f||Math.Abs(point.Y)>.98f)return;
            if(wetBed!=id){
                wetBed=id;wetBefore=cover.level;wetGround=cover.node;
                wetGround.MaterialOverlay=film??=MakeFilm();
            }
            PourAt=point;
            float litres=actor.AppliedLitres;
            WetRadius=.046f+.31f*Mathf.Sqrt(litres);
            WetOpacity=Math.Clamp(litres*16,0,1);soakFrom=-1;
        }else if(wetBed!=0&&id!=wetBed){
            // Cancellation releases the projection without marking the soil.
            if(topsoils[wetBed].level<=wetBefore){ClearPour();return;}
            if(soakFrom<0)soakFrom=clock;
            float elapsed=(clock-soakFrom)/2.3f;
            if(elapsed>=1){ClearPour();return;}
            WetOpacity=1-Mathf.SmoothStep(0,1,elapsed);
        }else return;
        float absorbed=1-WetOpacity;
        film!.SetShaderParameter("pour",new Vector4(PourAt.X,PourAt.Y,WetRadius+.21f*absorbed,WetOpacity));
        film.SetShaderParameter("absorbed",absorbed);
        film.SetShaderParameter("contact",hit);
    }
}
