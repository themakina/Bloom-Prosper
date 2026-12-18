using Godot;
using V=Godot.Vector3;
namespace Tal;

// Decorative flight paths carry no animal IDs or inventory. The economic
// pollination calculation remains exclusively in the simulation. Pollen,
// leaves and dust travel in the stream of the wind map (WindField.Cargo),
// the stream that also carries leaves and seeds through the night in the core.
internal sealed class LivingAir
{
    // Pollen, falling leaves, wild bees, butterflies, leaves blown along
    // the ground and dust.
    internal const int Kinds=6;
    readonly MultiMeshInstance3D[] nodes=new MultiMeshInstance3D[Kinds];
    static readonly ArrayMesh?[] templates=new ArrayMesh[Kinds];
    static Shader? shader,haze;
    readonly int[] totals=new int[Kinds];
    int quality=1;
    float dust,gust;
    bool loose;
    uint seed;
    // Leaves blown along the ground and dust start on the fields where they
    // lie: each instance sits on one field near the view, up to three to a
    // field, and keeps it while the field stays in view.
    const int Span=72;
    readonly byte[] ground=new byte[Span*Span*4];
    int groundRevision=-1;
    Vector2 view=new(1e6f,1e6f);
    readonly int[]?[] seats=new int[Kinds][];
    readonly Color[]?[] dice=new Color[Kinds][];
    readonly (int Revision,Vector2 View,int Count)[] seatedFor=new (int,Vector2,int)[Kinds];
    public int Visible=>nodes.Where(n=>n.Visible).Sum(n=>n.Multimesh.VisibleInstanceCount);
    internal bool Shows(int kind)=>nodes[kind].Visible;
    internal MultiMeshInstance3D Node(int kind)=>nodes[kind];
    // What drifts can be anywhere in the valley and beyond its edge.
    internal static readonly Aabb Reach=new(new(-46,-4,-46),new(92,22,92));

    public void Build(Node3D scene)
    {
        string[] names=["Blütenstaub","Herbstlaub","Wildbienen","Falter","Laubtreiben","Staub"];
        for(int type=0;type<nodes.Length;type++){
            // The compatibility renderer packs instance colour and custom
            // data together. Without a colour of its own everything turns black.
            var data=new MultiMesh{
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,UseCustomData=true,
                Mesh=templates[type]??=Insect(type),InstanceCount=type switch{0=>600,1=>188,2=>52,3=>31,4=>140,_=>90},
                VisibleInstanceCount=0
            };
            for(int i=0;i<data.InstanceCount;i++)data.SetInstanceColor(i,Colors.White);
            nodes[type]=new MultiMeshInstance3D{
                Name=names[type],Visible=false,Multimesh=data,ExtraCullMargin=6.6f,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
            };
            if(type is not (2 or 3))nodes[type].CustomAabb=Reach;
            if(type>=4){seats[type]=Enumerable.Repeat(-1,data.InstanceCount).ToArray();dice[type]=new Color[data.InstanceCount];}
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
        if(kind==5){
            // A square of dust that the shader rounds off.
            var hue=new Color("a8946f");
            foreach(var (x,y) in new[]{(-1f,-1f),(1f,-1f),(1f,1f),(-1f,-1f),(1f,1f),(-1f,1f)}){
                shape.SetColor(hue);shape.SetNormal(V.Back);shape.SetUV(new(x,y));
                shape.AddVertex(new(.5f*x,.5f*y,0));
            }
        }
        if(kind is 1 or 4){
            V a=new(-.053f,0,0),tip=new(.062f,0,0);
            foreach(int s in new[]{-1,1}){
                var b=new V(-.017f,.009f,s*.041f);var c=new V(.026f,-.004f,.029f*s);
                Tri(a,b,c,"d99b36");Tri(a,c,tip,s<0?"ca6832":"ae5a21");
                Tri(new(-.077f,0,0),a,new(-.042f,0,.003f*s),"743d13");
            }
        }
        if(kind is 2 or 3){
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
        var m=new ShaderMaterial{Shader=kind==5?haze??=new(){Code=Dust}:shader??=new(){Code=Motion}};
        m.SetShaderParameter("type_id",kind);
        WindField.BindCargo(m);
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
        seed=v.S.Seed;
        Array.Clear(totals,1,3);
        void Add(int kind,V at,int key)
        {
            var data=nodes[kind].Multimesh;
            if(totals[kind]>=data.InstanceCount)return;
            int i=totals[kind]++;
            float noise=Wind.Noise(v.S.Seed,key,i);
            var roll=new Color(noise,Wind.Noise(v.S.Seed,i,149),Wind.Noise(v.S.Seed,i,key),kind>=4?0:1);
            data.SetInstanceTransform(i,new(new Basis(V.Up,noise*Mathf.Tau),at));
            data.SetInstanceCustomData(i,roll);
            if(dice[kind] is {} rolled)rolled[i]=roll;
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
                at.Y+=Architecture.BedLift(site)+Math.Clamp(Valley.Atlas.Profiles[t.Crop].Height*.01f,.23f,1.73f)*.75f;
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
        // Pollen, leaves on the ground and dust start near the view.
        if(pollen)foreach(int kind in new[]{0,4,5})
            for(int i=0;i<nodes[kind].Multimesh.InstanceCount;i++)Add(kind,V.Zero,kind==0?i:1000*kind+i);
    }

    // Fields that give dust, the strongest regional gust of the moment and
    // whether leaves lie open and dry enough for the wind.
    internal void Conditions(float dusty,float strongest,bool leaves){dust=dusty;gust=strongest;loose=leaves;}

    // The fields of the wind map (dust, height, litter, blossom) and the spot
    // the view looks at (bp_focus). Seats move only once it has gone two metres.
    internal void Ground(ReadOnlySpan<byte> pickup,int revision,Vector2 centre)
    {
        if(revision!=groundRevision){pickup.CopyTo(ground);groundRevision=revision;}
        if(view.DistanceTo(centre)>=2)view=centre;
    }

    // Field index times four plus copy for each drawn instance, -1 when free.
    internal ReadOnlySpan<int> Seats(int kind)=>seats[kind]!.AsSpan(0,nodes[kind].Multimesh.VisibleInstanceCount);

    void Seat(int kind,int count)
    {
        seatedFor[kind]=(groundRevision,view,count);
        var data=nodes[kind].Multimesh;
        var taken=seats[kind]!;
        var rolled=dice[kind]!;
        // Copies: leaves from 8, 20 and 45 units of litter, dust from a
        // source of 1, 30 and 70 percent. A fixed shuffle spreads the seats
        // over the view when there are more fields than instances.
        int channel=kind==4?2:0,radius=kind==4?13:15;
        int cx=(int)MathF.Floor(view.X)+36,cz=(int)MathF.Floor(view.Y)+36;
        var wanted=new List<(float Order,int Slot)>();
        for(int z=Math.Max(0,cz-radius);z<=Math.Min(Span-1,cz+radius);z++)
            for(int x=Math.Max(0,cx-radius);x<=Math.Min(Span-1,cx+radius);x++){
                int i=z*Span+x,amount=ground[4*i+channel];
                int copies=kind==4?(amount>=8?1:0)+(amount>=20?1:0)+(amount>=45?1:0)
                    :(amount>=3?1:0)+(amount>=77?1:0)+(amount>=179?1:0);
                for(int c=0;c<copies;c++)wanted.Add((c+Wind.Noise(seed,i,31*kind+c),4*i+c));
            }
        wanted.Sort();
        if(wanted.Count>count)wanted.RemoveRange(count,wanted.Count-count);
        var open=wanted.Select(w=>w.Slot).ToHashSet();
        var moved=new List<int>();
        for(int n=0;n<taken.Length;n++){
            if(taken[n]<0)continue;
            if(n<count&&open.Remove(taken[n]))continue;
            taken[n]=-1;moved.Add(n);
        }
        int next=0;
        foreach(var (_,slot) in wanted){
            if(!open.Contains(slot))continue;
            while(taken[next]>=0)next++;
            taken[next]=slot;moved.Add(next);
        }
        foreach(int n in moved){
            int slot=taken[n],i=slot>>2;
            var at=slot<0?V.Zero:new V(i%Span-36+.5f,0,i/Span-36+.5f);
            data.SetInstanceTransform(n,new(new Basis(V.Up,rolled[n].R*Mathf.Tau),at));
            data.SetInstanceCustomData(n,rolled[n] with {A=slot<0?0:1});
        }
    }

    public void Show(int season,string weather,float day)
    {
        bool fly=season<3&&day>.3f&&weather is "sun" or "cloud";
        // Leaves and dust leave the ground where the gust at the place
        // reaches their threshold. A gap speeds the open wind up by a third.
        float strongest=gust*1.35f;
        for(int k=0;k<nodes.Length;k++){
            bool on=quality!=0&&totals[k]!=0&&k switch{
                0=>fly&&season<2,
                1=>season==2,
                4=>loose&&strongest>=ClimateGrid.LeafGust&&weather is "sun" or "cloud",
                5=>dust>0&&strongest>=ClimateGrid.DustGust,
                _=>fly};
            if(nodes[k].Visible!=on)nodes[k].Visible=on;
            if(!on)continue;
            int count=Math.Min(totals[k],1+(int)(totals[k]*(quality switch{1=>.23f,2=>.56f,_=>1f})));
            if(nodes[k].Multimesh.VisibleInstanceCount!=count)nodes[k].Multimesh.VisibleInstanceCount=count;
            if(k>=4&&seatedFor[k]!=(groundRevision,view,count))Seat(k,count);
        }
    }

    const string Motion="""
        shader_type spatial;
        render_mode cull_disabled;
        """+WindField.Code+WindField.Cargo+"""
        uniform int type_id;
        void vertex(){
            vec3 eye=MAIN_CAM_INV_VIEW_MATRIX[3].xyz;
            vec3 start=MODEL_MATRIX[3].xyz;
            vec3 dice=INSTANCE_CUSTOM.xyz;
            float a=dice.x*6.283;
            float t=bp_wind.w*(.74+.57*dice.y)+a;
            vec3 p=VERTEX;
            float size=.75+.49*dice.z;
            vec2 centre=bp_focus.xz;
            uint id=uint(INSTANCE_ID);
            if(type_id==0){
                // A life lasts while the open air covers twelve metres and
                // starts at a new spot around the place the view looks at.
                // Only a flowering meadow gives pollen. It follows the air of
                // each place: round the houses, through the gaps, into the
                // pocket behind a wall. Far off a grain keeps a few pixels.
                float run=bp_drift.z/12.+dice.x;
                float life=fract(run);
                vec2 spawn=tile_spot(centre,roll2(id,uint(run)),36.);
                float chance=roll2(id+7919u,uint(run)).x;
                vec2 at=carried(spawn,life*12.);
                vec4 air=air_stream(at);
                start=vec3(at.x,ground_at(at)+.24+1.45*dice.z+.55*life*air.w+.12*sin(t),at.y);
                start.xz+=vec2(sin(1.7*t),cos(1.3*t))*(.05+.3*air.w);
                vec2 off=abs(spawn-centre);
                size*=step(chance,ground_of(spawn).a*1.15)*smoothstep(0.,.08,life)*(1.-smoothstep(.82,1.,life))
                    *(1.-smoothstep(11.,16.,max(off.x,off.y)))*max(1.,distance(start,eye)/6.);
                p=INV_VIEW_MATRIX[0].xyz*p.x+INV_VIEW_MATRIX[1].xyz*p.y;
            }else if(type_id==1){
                // A leaf leaves the crown and falls for about four seconds
                // while the air of each place carries it, then lies a moment.
                float rate=.173*(.74+.57*dice.y);
                float run=bp_wind.w*rate+dice.z;
                float life=fract(run);
                vec2 r=roll2(id,uint(run));
                vec2 release=start.xz+(r-.5)*3.4;
                float fall=smoothstep(0.,.62,life);
                vec2 at=carried(release,min(16.,.82*bp_wind.z*min(life,.62)/rate));
                float spin=t*5.*(1.-step(.62,life));
                p.yz=mat2(vec2(cos(spin),sin(spin)),vec2(-sin(spin),cos(spin)))*p.yz;
                start=vec3(at.x,mix(start.y-.5*r.y,ground_at(at)+.03,fall),at.y);
                start.xz+=vec2(.22*sin(t*3.),.17*cos(t*2.1))*(1.-fall);
                size*=smoothstep(0.,.05,life)*(1.-smoothstep(.88,1.,life))*smoothstep(.0,.39,bp_season.y);
            }else if(type_id==4){
                // Leaves lying open. At each crest of a gust that reaches
                // 4.5 m/s at their place a few lift off and tumble one to five
                // metres along its air, to rest where it lets go: at the foot
                // of a wall, in the pocket behind it, before a fence.
                float run=bp_drift.w*.247/6.2831853+dice.x;
                float round_=fract(run);
                vec2 spawn=start.xz+(roll2(id,uint(run))-.5)*.9;
                float strength=bp_wind.z*air_stream(spawn).z;
                float lift=clamp((strength-4.5)/4.5,0.,1.);
                vec2 crest=gust_clock(spawn);
                float lifted=step(7.5,ground_of(spawn).b*255.)*step(4.5,strength)*step(crest.x,round_*crest.y);
                // Seated around the spot the view looks at (Seat).
                vec2 off=abs(spawn-bp_focus.xz);
                float moving=clamp(crest.x/1.6,0.,1.);
                vec2 at=carried(spawn,(1.+4.*lift)*smoothstep(0.,1.,moving));
                float spin=(7.+9.*lift)*moving;
                p.yz=mat2(vec2(cos(spin),sin(spin)),vec2(-sin(spin),cos(spin)))*p.yz;
                start=vec3(at.x,ground_at(at)+.03+(.08+.3*lift)*sin(3.1415927*moving),at.y);
                size*=INSTANCE_CUSTOM.w*lifted*smoothstep(0.,.15,crest.x)*(1.-smoothstep(.5*crest.y,.9*crest.y,crest.x))
                    *(1.-smoothstep(.9,1.,round_))*(1.-smoothstep(9.,13.,max(off.x,off.y)));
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
            if(type_id!=0&&type_id!=4)size*=1.-smoothstep(14.,28.,distance(start,eye));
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

    // One puff per crest of the gust front. Dry, bare ground gives dust
    // once the gust at the place reaches 5.5 m/s. The puff rises, drifts
    // with the air of the place and thins out.
    const string Dust="""
        shader_type spatial;
        render_mode blend_mix,depth_draw_never,cull_disabled,unshaded,shadows_disabled;
        """+WindField.Code+WindField.Cargo+"""
        uniform int type_id;
        varying float opacity;
        varying vec2 disc;
        varying float grain;
        void vertex(){
            vec3 dice=INSTANCE_CUSTOM.xyz;
            uint id=uint(INSTANCE_ID);
            float run=bp_drift.w*.247/6.2831853+dice.x;
            float round_=fract(run);
            vec2 spawn=MODEL_MATRIX[3].xz+(roll2(id,uint(run))-.5)*.9;
            float strength=bp_wind.z*air_stream(spawn).z;
            vec2 crest=gust_clock(spawn);
            float source=ground_of(spawn).r;
            float age=clamp(crest.x/3.5,0.,1.);
            vec2 at=carried(spawn,min(16.,.8*strength*crest.x));
            vec2 off=abs(spawn-bp_focus.xz);
            opacity=INSTANCE_CUSTOM.w*step(.01,source)*step(5.5,strength)*step(crest.x,round_*crest.y)
                *(.14+.22*source)*smoothstep(0.,.06,age)*(1.-smoothstep(.4,1.,age))
                *(1.-smoothstep(.9,1.,round_))*(1.-smoothstep(10.,15.,max(off.x,off.y)));
            vec3 start=vec3(at.x,ground_at(at)+.12+(.5+1.3*source)*sqrt(age),at.y);
            float size=(.35+1.6*age)*(.8+.4*dice.y)*step(.001,opacity);
            disc=UV;
            grain=dice.z*6.2831853;
            vec3 corner=INV_VIEW_MATRIX[0].xyz*VERTEX.x+INV_VIEW_MATRIX[1].xyz*VERTEX.y;
            VERTEX=transpose(mat3(MODEL_MATRIX))*(start+corner*size-MODEL_MATRIX[3].xyz);
        }
        void fragment(){
            vec3 c=COLOR.rgb;
            ALBEDO=(OUTPUT_IS_SRGB?c:pow(c,vec3(2.2)))*(.32+.68*bp_light.w);
            // A lumpy rather than a round cloud.
            float lump=.72+.28*sin(disc.x*4.1+grain)*sin(disc.y*3.7+1.7*grain);
            ALPHA=opacity*lump*(1.-smoothstep(.1,1.,dot(disc,disc)));
        }
        """;
}
