using Godot;
namespace Tal;

public static partial class Architecture
{
    // UV.x spans a petal or a leaf, UV.y measures distance from its base.
    // Leaves use y=0..1, petals y=2..3. Both sides share a single sheet.
    const string BorderCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        """+WindField.Code+SurfaceSet.Detail+LeafPrint.Code+"""
        global uniform vec4 bp_air;
        varying vec3 point;
        void vertex(){
            point=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
            float moving=smoothstep(.05,1.,mod(UV.y,2.));
            vec2 air=breeze(point,.12,surroundings(point.xz).r);
            vec3 offset=vec3(air.x,0.,air.y)*.009;
            offset.y-=bp_air.y*.003;
            VERTEX+=transpose(mat3(MODEL_MATRIX))*offset*moving;
        }
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            float t=mod(UV.y,2.);
            float rim=abs(UV.x);
            float petal=step(1.5,UV.y);
            float spine=1.-smoothstep(.01,.05+fwidth(rim),rim);
            float vein=sin((t-rim*.19-rim*rim*.07)*46.);
            float warp=sin(UV.x*23./(.38+t));
            float closeup=1.-smoothstep(3.,12.,length(VERTEX));
            float frost=max(bp_weather.z,bp_air.z*.51)*smoothstep(.25,.93,dot(NORMAL,VIEW_MATRIX[1].xyz));
            vec3 c=COLOR.rgb*(.79+.23*t+.045*rim);
            c*=1.+closeup*mix(.14*spine+.062*vein,.052*warp,petal);
            float wax=0.;
        float thickness=0.;
        if(petal<.5&&bp_detail>.5){
            leaf_tissue(vec2(UV.x,t),1.,VERTEX,FRONT_FACING?1.:-1.,detail_weight(length(VERTEX)),NORMAL,c,wax,thickness);
        }
        c=mix(c,vec3(.79,.84,.85),frost*.84);
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            ROUGHNESS=.67+.46*wax-.27*max(bp_air.y,bp_air.x);
            BACKLIGHT=ALBEDO*(.27+.23*petal+.119*thickness);
        }
        """;
    const string WovenCode="""
        shader_type spatial;
        render_mode cull_disabled, diffuse_burley;
        global uniform vec4 bp_weather;
        global uniform vec4 bp_air;
        uniform sampler2D weave_colour : filter_linear_mipmap_anisotropic, repeat_enable;
        uniform sampler2D weave_normal : filter_linear_mipmap,repeat_enable;
        uniform sampler2D weave_rough : filter_linear_mipmap,repeat_enable;
        """+SurfaceSet.Detail+"""
        varying vec3 p;
        void vertex(){p=VERTEX;}
        void fragment(){
            if(!FRONT_FACING) NORMAL=-NORMAL;
            vec2 thread=vec2(p.x+p.y,p.z+p.y)*730.;
            float visible=1.-smoothstep(.45,2.4,length(fwidth(thread)));
            float jacquard=sin(thread.x)*cos(thread.y)*visible;
            float fade=sin(dot(p,vec3(21.,37.,23.)))*.011;
            float wet=bp_air.y;
            vec3 body=COLOR.rgb*(1.+.094*jacquard+fade-.16*wet);
            vec2 cloth=vec2(p.x+p.y*.85,p.z+p.y*.76)*3.78;
            float close=detail_weight(length(VERTEX));
            body*=mix(vec3(1.),texture(weave_colour,cloth).rgb/vec3(.761,.669,.615),close);
            NORMAL=surface_normal(VERTEX,NORMAL,cloth,texture(weave_normal,cloth).rg*2.-1.,.51*close);
            body=mix(body,vec3(.85,.87,.89),bp_weather.z*.78*smoothstep(.2,.9,dot(NORMAL,VIEW_MATRIX[1].xyz)));
            ALBEDO=OUTPUT_IS_SRGB?body:pow(body,vec3(2.2));
            BACKLIGHT=.21*ALBEDO;
            ROUGHNESS=.87-.15*wet+.16*close*(texture(weave_rough,cloth).r-.74);
        }
        """;

    sealed partial class Builder
    {
        void Lamina(Vector3 basePoint,Vector3 end,Vector3 top,float width,Color c,bool petal)
        {
            if(!surfaces.TryGetValue(Coat.Herb,out var s))surfaces[Coat.Herb]=s=new();
            var along=end-basePoint;
            var across=along.Cross(top).Normalized();
            if(across.IsZeroApprox())return;
            top=across.Cross(along.Normalized());

            int first=s.position.Count;
            int parts=petal?4:3;
            int middle=first+3*(parts/2),tip=first+3*parts;
            s.far.AddRange([first+1,middle,middle+2,middle,tip+1,middle+2]);
            for(int k=0;k<=parts;k++){
                float t=(float)k/parts;
                float a=petal?.17f+.83f*Mathf.Sin(2.47f*t):.035f+.965f*Mathf.Sin(3.125f*t);
                float lift=petal?-.41f:.58f;
                var mid=basePoint+along*t+top*(lift*width*Mathf.Sin(Mathf.Pi*t));
                var tangent=along+top*(lift*width*Mathf.Pi*Mathf.Cos(Mathf.Pi*t));
                var normal=across.Cross(tangent).Normalized();
                for(int side=-1;side<=1;side++){
                    float folded=side==0?0:petal?.31f:.22f;
                    var edge=mid+across*(side*a*width)+top*(a*width*folded);
                    if(petal&&k==parts&&side!=0)edge-=along*.087f;
                    var n=basis*(normal-across*(side*folded)).Normalized();
                    s.Add(origin+basis*edge,n,new(side,t+(petal?2:0)),c);
                    if(k==0||side<0)continue;
                    int f=first+(k-1)*3+side;
                    s.indices.Add(f);s.indices.Add(f+3);s.indices.Add(f+1);
                    s.indices.Add(f+1);s.indices.Add(f+3);s.indices.Add(f+4);
                }
            }
        }

        void Coneflower(Vector3 p,Vector3 n,float size,Color petal,int count,float phase)
        {
            var a=n.Cross(Mathf.Abs(n.Z)<.91f?Z:Y).Normalized();
            var b=n.Cross(a);
            for(int i=0;i<count;i++){
                float angle=phase+i*Mathf.Tau/count;
                var dir=a*Mathf.Cos(angle)+b*Mathf.Sin(angle);
                var end=p+(dir*(.97f+.085f*Mathf.Sin(i*7.2f))+n*(.065f+.17f*Mathf.Cos(i*4.6f)))*size;
                Lamina(p+dir*(size*.088f),end,n,size*2.41f/count,Tone(petal,.97f+.09f*Mathf.Sin(angle+phase)),true);
            }
            Turn(p-n*(.07f*size),p+n*(.153f*size),size*.205f,size*.245f,new("ad581b"),Coat.Stoneware,10,false);
            Turn(p+n*(.153f*size),p+n*(.24f*size),size*.248f,size*.105f,new("e9a434"),Coat.Stoneware,10);
        }

        void Crock(Vector3 at,float r,float height,Color clay,int steps=24)
        {
            var light=clay.Lerp(chalk,.2f);
            float lip=height*.847f;
            Wheel(at,clay,Coat.Stoneware,steps,(0,0),(.63f*r,0),(.672f*r,.014f),(.667f*r,.031f),
                (.713f*r,.052f),(.897f*r,lip-.021f),(.894f*r,lip),(.98f*r,lip+.005f),
                (r,lip+.013f),(r,height-.009f),(.973f*r,height),(.89f*r,height),(.871f*r,height-.008f),
                (.81f*r,height*.78f),(.61f*r,height*.17f));
            Wheel(at,light,Coat.Stoneware,steps,(.901f*r,lip-.041f),(.917f*r,lip-.032f),(.897f*r,lip-.025f));
            Turn(at+Y*(height*.89f),at+Y*(height*.916f),r*.85f,r*.865f,new("39291e"),Coat.Lime,steps);
        }

        void TerraceFlowers(int season,Color accent)
        {
            var oakColour=new Color("976139");
            // Edge framing also contains the mix of ornamental grasses and coneflowers.
            for(int layer=0;layer<3;layer++){
                var y=Y*(.141f+.114f*layer);
                foreach(int side in new[]{-1,1}){
                    Lath(y+new Vector3(-1.644f,0,side*1.12f),X*.581f,Y*.11f,.042f,Vary(oakColour));
                    Lath(y+new Vector3(-1.644f+side*.27f,0,0),Z*2.194f,Y*.11f,.042f,Vary(oakColour));
                }
            }
            Box(-1.644f,.241f,0,.511f,.276f,2.2f,new("483527"),Coat.Lime);
            for(int j=0;j<10;j++){
                var root=new Vector3(-1.65f+Rand(-.108f,.111f),.378f,-.958f+.209f*j);
                Color green=season switch{0=>new("729846"),1=>new("51724a"),2=>new("878548"),_=>new("a28c61")};
                float phase=j*2.39996f;
                for(int i=0;i<15;i++){
                    float a=phase+i*2.39996f;
                    var dir=X*Mathf.Cos(a)+Z*Mathf.Sin(a);
                    var end=root+dir*Rand(.055f,.189f)+Y*Rand(.067f,j%3==1?.42f:.24f);
                    Lamina(root,end,Y,j%3==1?.009f:.033f,Vary(green,.23f),false);
                }
                if(j%3==1)continue;
                for(int i=0;i<4;i++){
                    var d=new Vector3(Mathf.Cos(phase+i),0,Mathf.Sin(phase+i));
                    var top=root+Y*Rand(.26f,.52f)+d*.116f;
                    var bend=root.Lerp(top,.65f)+d*.038f;
                    Beam(root,bend,.006f,.006f,green,Coat.Lime);
                    Beam(bend,top,.006f,.005f,green,Coat.Lime);
                    if(season==3||season==2&&i%2==0){
                        Turn(top,top+Y*.043f,.023f,.011f,old,Coat.Lime,7);
                        continue;
                    }
                    var tint=j%3==2?new Color("f0dbb5"):season==0?new("8666a9"):new("c95358");
                    Coneflower(top,(Y+d*.62f).Normalized(),Rand(.046f,.072f),Vary(tint),10,phase+i);
                }
            }
            var centre=new Vector3(1.624f,.076f,-.953f);
            Crock(centre,.256f,.407f,accent,32);
            for(int i=0;i<49;i++){
                float a=i*2.39996f;
                var end=X*Mathf.Cos(a)+Z*Mathf.Sin(a);
                var p=centre+Y*.376f+end*Rand(0,.131f);
                Lamina(p,p+end*Rand(.047f,.203f)+Y*Rand(.056f,.44f),Y,.015f,Vary(new("668151"),.28f),false);
            }
        }
    }
}
