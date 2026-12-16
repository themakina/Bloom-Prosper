using Godot;
using V=Godot.Vector3;
namespace Tal;

// Decorative flight paths carry no animal IDs or inventory. The economic
// pollination calculation remains exclusively in the simulation.
internal sealed class LivingAir
{
    readonly MultiMeshInstance3D[] nodes=new MultiMeshInstance3D[4];
    static readonly ArrayMesh?[] templates=new ArrayMesh[4];
    static Shader? shader;
    readonly int[] totals=new int[4];
    int quality=1;
    public int Visible=>nodes.Where(n=>n.Visible).Sum(n=>n.Multimesh.VisibleInstanceCount);

    public void Build(Node3D scene)
    {
        string[] names=["Blütenstaub","Herbstlaub","Wildbienen","Falter"];
        for(int type=0;type<nodes.Length;type++){
            // The compatibility renderer packs instance colour and custom
            // data together. Without a colour of its own everything turns black.
            var data=new MultiMesh{
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,UseCustomData=true,
                Mesh=templates[type]??=Insect(type),InstanceCount=type switch{0=>416,1=>188,2=>52,_=>31},
                VisibleInstanceCount=0
            };
            for(int i=0;i<data.InstanceCount;i++)data.SetInstanceColor(i,Colors.White);
            nodes[type]=new MultiMeshInstance3D{
                Name=names[type],Visible=false,Multimesh=data,ExtraCullMargin=6.6f,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
            };
            scene.AddChild(nodes[type]);
        }
    }

    static ArrayMesh Insect(int kind)
    {
        using var shape=new SurfaceTool();
        shape.Begin(Mesh.PrimitiveType.Triangles);
        void Point(V p,Color hue,float wing){
            shape.SetColor(hue);
            shape.SetNormal(V.Up);
            shape.SetUV(new Vector2(wing,0));
            shape.AddVertex(p);
        }
        void Tri(V a,V b,V c,string color,float wing=0){
            var hue=new Color(color);
            Point(a,hue,wing);Point(b,hue,wing);Point(c,hue,wing);
        }
        if(kind==0)Tri(new(-.009f,0,0),new(.008f,.002f,0),new(0,.012f,0),"fae6a2");
        if(kind==1){
            V a=new(-.053f,0,0),tip=new(.062f,0,0);
            foreach(int s in new[]{-1,1}){
                var b=new V(-.017f,.009f,s*.041f);var c=new V(.026f,-.004f,.029f*s);
                Tri(a,b,c,"d99b36");Tri(a,c,tip,s<0?"ca6832":"ae5a21");
                Tri(new(-.077f,0,0),a,new(-.042f,0,.003f*s),"743d13");
            }
        }
        if(kind>=2){
            for(int s=-1;s<=1;s+=2){
                float x=s*(kind==2?.03f:.067f);
                Tri(new(-.008f,.006f,.017f),new(.008f,.006f,.017f),new(0,.005f,-.036f),"453228");
                Tri(new(0,.012f,.017f),new(.009f*s,0,.021f),new(0,.006f,-.036f),"624029");
                if(kind==2){
                    Tri(new(0,0,.011f),new(x,.001f,.021f),new(x*.82f,0,-.007f),"fff5c5",s);
                    Tri(new(.001f,0,0),new(x*.81f,0,-.007f),new(0,0,-.011f),"cce0d7",s);
                    foreach(float z in new[]{0,-.013f})Tri(new(-.008f,.009f,z),new(.009f,.009f,z),new(0,.01f,z+.011f),"df9d28");
                }else{
                    V a=new(0,0,.018f),b=new(x*.79f,0,.046f),c=new(x,0,.039f),d=new(x*.77f,0,.003f);
                    V e=new(x*.71f,0,-.028f),f=new(x*.42f,0,-.042f),g=new(0,0,-.013f);
                    Tri(a,b,d,"eb8b24",s);Tri(b,c,d,"493233",s);Tri(a,d,g,"ffbd43",s);
                    Tri(g,d,e,"dd742b",s);Tri(g,e,f,"53342e",s);
                    Tri(new(x*.74f,.001f,.027f),new(x*.8f,.001f,.035f),new(x*.91f,.001f,.034f),"fcefc1",s);
                }
            }
        }
        var m=new ShaderMaterial{Shader=shader??=new(){Code=Motion}};
        m.SetShaderParameter("type_id",kind);
        WindField.Bind(m);
        shape.SetMaterial(m);
        return shape.Commit();
    }

    internal int Quality=>quality;
    internal void Configure(int density)=>quality=density;
    ClimateGrid? habitat;
    public void Place(Valley v)
    {
        if(habitat==v.Climate)return;
        bool pollen=habitat==null;
        habitat=v.Climate;
        Array.Clear(totals,1,3);
        void Add(int kind,V at,int key)
        {
            var data=nodes[kind].Multimesh;
            if(totals[kind]>=data.InstanceCount)return;
            int i=totals[kind]++;
            float noise=Wind.Noise(v.S.Seed,key,i);
            data.SetInstanceTransform(i,new(new Basis(V.Up,noise*Mathf.Tau),at));
            data.SetInstanceCustomData(i,new(noise,Wind.Noise(v.S.Seed,i,149),Wind.Noise(v.S.Seed,i,key),1));
        }
        var beds=v.F.Tiles.ToDictionary(t=>t.Id);
        foreach(var site in v.S.Sites){
            var at=WorldView.Locate(site);
            at.Y=(float)v.Elevation(at.X,at.Z);
            bool tree=site.Kind is "wood" or "apple";
            if(tree){
                bool young=site.Kind=="apple"&&v.Fruit(site.Id)?.Stage<2;
                if(young)continue;
                for(int i=0;i<10;i++)Add(1,at+V.Up*(site.Kind=="apple"?3.67f:5.14f),site.Id);
                if(v.F.Season!=0)continue;
                at.Y+=2.68f;
            }else if(site.Kind=="bed"&&beds.GetValueOrDefault(site.Id) is {Age:>0} t&&WorldView.PhaseOf(t)>=2){
                at.Y+=Math.Clamp(Valley.Atlas.Profiles[t.Crop].Height*.01f,.23f,1.73f)*.75f;
            }else if(site.Kind=="pot"||site.Kind=="border")at.Y+=.64f;
            else continue;
            Add(2,at,site.Id);
            if(site.Id%2==0)Add(3,at,site.Id);
        }
        for(int i=0;i<94;i++){
            int x=(int)(Wind.Noise(v.S.Seed,34,i)*24)-12,z=(int)(Wind.Noise(v.S.Seed,12,i)*24)-12;
            var cell=new Cell(x,z);
            var at=new V(x+.5f,(float)v.Elevation(x+.5,z+.5)+.25f,z+.5f);
            if(v.At(cell)!=null||v.FloraAt(cell).Bloom<.7f)continue;
            if(i%6==0)Add(2,at,i);
            if(i%9==0)Add(3,at,i);
        }
        if(pollen)for(int i=0;i<nodes[0].Multimesh.InstanceCount;i++)Add(0,V.Zero,i);
    }

    public void Show(int season,string weather,float day)
    {
        bool fly=season<3&&day>.3f&&weather is "sun" or "cloud";
        for(int k=0;k<4;k++){
            bool on=quality!=0&&totals[k]!=0&&(k==1?season==2:fly&&(k!=0||season<2));
            if(nodes[k].Visible!=on)nodes[k].Visible=on;
            if(!on)continue;
            int count=Math.Min(totals[k],1+(int)(totals[k]*(quality switch{1=>.23f,2=>.56f,_=>1f})));
            if(nodes[k].Multimesh.VisibleInstanceCount!=count)nodes[k].Multimesh.VisibleInstanceCount=count;
        }
    }

    const string Motion="""
        shader_type spatial;
        render_mode cull_disabled;
        """+WindField.Code+"""
        uniform int type_id;
        void vertex(){
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 start=MODEL_MATRIX[3].xyz;
            vec3 dice=INSTANCE_CUSTOM.xyz;
            float a=dice.x*6.283;
            float t=bp_wind.w*(.74+.57*dice.y)+a;
            vec3 p=VERTEX;
            float size=.75+.49*dice.z;
            if(type_id==0){
                vec3 centre=eye-MAIN_CAM_INV_VIEW_MATRIX[2].xyz*7.;
                vec3 origin=dice*vec3(113.,6.,113.);
                origin.y=.21+mod(origin.y+.11*bp_wind.w+.31*sin(t),4.);
                origin.xz+=bp_wind.xy*(bp_wind.w*.29)+vec2(sin(t),cos(.81*t))*.26;
                vec2 delta=mod(origin.xz-centre.xz+10.,20.)-10.;
                start=vec3(centre.x+delta.x,origin.y,centre.z+delta.y);
                size*=1.-smoothstep(7.,10.,max(abs(delta.x),abs(delta.y)));
                p=INV_VIEW_MATRIX[0].xyz*p.x+INV_VIEW_MATRIX[1].xyz*p.y;
            }else if(type_id==1){
                float life=fract(.173*t+dice.z);
                float fall=life*life*.42+.58*life;
                vec4 zone=surroundings(start.xz);
                start.y*=1.-fall;
                start.xz+=vec2(cos(a),sin(a))*(.32+1.47*dice.y);
                start.xz+=breeze(start,.27,zone.r)*life*.93+vec2(.32*sin(t*3.),.24*cos(t*2.1));
                p.yz=mat2(vec2(cos(t*5.),sin(t*5.)),vec2(-sin(t*5.),cos(t*5.)))*p.yz;
                size*=smoothstep(.0,.09,life)*(1.-smoothstep(.78,1.,life))*smoothstep(.0,.39,bp_season.y);
            }else{
                float theta=1.71*t+sin(t*.96);
                float approach=smoothstep(-.89,.2,sin(t*.89+a));
                float radius=.117+approach*(.33+dice.y*.45);
                start.xz+=vec2(sin(theta),cos(theta))*radius;
                start.y+=.118+approach*(.28+.21*cos(t*4.7))+.042*sin(t*6.);
                float flap=.41+.89*sin(t*(type_id==2?78.:32.));
                p.y+=abs(p.x)*sin(flap);
                p.x*=cos(flap);
                p.xz=mat2(vec2(sin(theta),cos(theta)),vec2(cos(theta),-sin(theta)))*p.xz;
                if(type_id==3&&dice.y<.35)COLOR.rgb=COLOR.bgr;
            }
            size*=1.-smoothstep(14.,28.,distance(start,eye));
            size*=smoothstep(.38,1.27,distance(start,eye));
            VERTEX=transpose(mat3(MODEL_MATRIX))*(start+p*size-MODEL_MATRIX[3].xyz);
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            if(!FRONT_FACING)NORMAL=-NORMAL;
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            BACKLIGHT=ALBEDO*.47;
            EMISSION=ALBEDO*(type_id==0?.26:.057);
            ROUGHNESS=.84;
        }
        """;
}
