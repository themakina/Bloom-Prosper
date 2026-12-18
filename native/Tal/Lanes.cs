using Godot;
using static System.MathF;
namespace Tal;

/// <summary>Single-surface meshes cached by neighbourhood and paving pattern. All connections
/// use world axes. The caller places the model at the centre of its site.</summary>
public static class Lanes
{
    static readonly ArrayMesh?[] gravel = new ArrayMesh?[256], flags=new ArrayMesh?[256], timber = new ArrayMesh?[258];
    static readonly ArrayMesh?[,] slabs=new ArrayMesh?[256,4];
    static ShaderMaterial? stone,paving,cobbles;
    static ShaderMaterial? oak;
    static readonly Vector3 X=Vector3.Right, Y=Vector3.Up, Z=Vector3.Back;
    const int N=1,E=2,S=4,W=8,NE=16,SE=32,SW=64,NW=128;
    const float HalfRoot=.707106781187f;

    public static Node3D Model(Site b,int mask,Relief? terrain=null)
    {
        mask &= 255;
        if(b.Kind=="path"){
        // A change to a neighbouring tile must not reshuffle the stones underfoot.
        int pattern=(b.At.X*3+b.At.Z+2*((b.At.X>>2)^(b.At.Z>>2)))&3;
        var flat=b.Pavers&&b.Owner!=1
            ?(slabs[mask,pattern]??=Road(mask,true,pattern))
            :((b.Pavers?flags:gravel)[mask]??=Road(mask,b.Pavers));
        var lane=new MeshInstance3D{
            Mesh=OnSlope(flat,terrain,b),CastShadow=GeometryInstance3D.ShadowCastingSetting.Off
        };
        if(b.Owner==1){
            if(cobbles==null){
                cobbles=PavedSurface();
                Haven.Get("Stein","Boden","Dorf").Bind(cobbles,"flags");
                cobbles.SetShaderParameter("square",true);
                cobbles.ResourceName="Dorfpflaster";
            }
            lane.MaterialOverride=cobbles;
        }else if(b.Pavers){
            if(paving==null){
                paving=PavedSurface();
                Haven.Get("Stein","Boden").Bind(paving,"flags");
                paving.SetShaderParameter("paving",true);
                paving.ResourceName="Hofplatten";
            }
            lane.MaterialOverride=paving;
        }
        return lane;}
        // At a right-angle bend the two outer posts already connect through the corner.
        // Never add a diagonal chord across that gap, nor cross-braces on a 2×2 block.
        if((mask&(N|E))!=0)mask&=~NE;
        if((mask&(S|E))!=0)mask&=~SE;
        if((mask&(S|W))!=0)mask&=~SW;
        if((mask&(N|W))!=0)mask&=~NW;
        int k=mask==0?256+(b.Dir&1):mask;
        return new MeshInstance3D{Mesh=timber[k]??=Rail(mask,b.Dir)};
    }

    static ArrayMesh OnSlope(ArrayMesh flat,Relief? terrain,Site b)
    {
        if(terrain==null)return flat;
        float At(float dx,float dz)=>(float)terrain.Sample(b.X+dx,b.Z+dz);
        float h=At(0,0);
        using var a=flat.SurfaceGetArrays(0);
        var vertices=a[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        var normals=a[(int)Mesh.ArrayType.Normal].AsVector3Array();
        bool changed=false;
        for(int i=0;i<vertices.Length;i++){
            float x=vertices[i].X,z=vertices[i].Z;
            float y=At(x,z)-h;
            vertices[i].Y+=y;
            var slope=new Vector3(At(x-.04f,z)-At(x+.04f,z),0,At(x,z-.04f)-At(x,z+.04f))/.08f;
            normals[i]=(normals[i]+slope*normals[i].Y).Normalized();
            changed|=Abs(y)>.00001f;
        }
        if(!changed)return flat;
        a[(int)Mesh.ArrayType.Vertex]=vertices;
        a[(int)Mesh.ArrayType.Normal]=normals;
        var road=new ArrayMesh();
        road.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);
        road.SurfaceSetMaterial(0,flat.SurfaceGetMaterial(0));
        return road;
    }

    sealed class Geometry
    {
        readonly List<Vector3> pos=[],normal=[];
        readonly List<Vector2> uv=[];
        readonly List<Color> colors=[];
        readonly List<int> indices=[];
        public int Add(Vector3 p,Vector3 n,Vector2 u,Color color)
        {
            pos.Add(p);normal.Add(n);uv.Add(u);colors.Add(color);
            return pos.Count-1;
        }
        public void Face(int a,int b,int c,Vector3 outside)
        {
            var n=(pos[b]-pos[a]).Cross(pos[c]-pos[a]);
            if(n.LengthSquared()<1e-14f)return;
            if(n.Dot(outside)>0)(b,c)=(c,b);
            indices.Add(a);indices.Add(b);indices.Add(c);
        }
        // Shared, slightly skewed courses. Project the outer grid onto the
        // existing road crown, including dead ends, bends and diagonal joins.
        void Flagstones(int mask,int pattern,Func<float,float,float> height)
        {
            var rng=new Random(7717+pattern*331);
            float Offset(float radius)=>(rng.NextSingle()*2-1)*radius;
            int columns=(mask&(E|W))==0?2:3,rows=(mask&(N|S))==0?2:3;
            var grid=new Vector3[columns+1,rows+1];
            for(int j=0;j<=rows;j++)for(int i=0;i<=columns;i++){
                float x=(float)i/columns-.5f,z=(float)j/rows-.5f;
                if(i!=0&&i!=columns)x+=Offset(.072f);
                if(j!=0&&j!=rows)z+=Offset(.067f);
                float scale=1;
                if(height(x,z)<.068f){
                    float lo=0,hi=1;
                    for(int k=0;k<8;k++){
                        float mid=(lo+hi)*.5f;
                        if(height(x*mid,z*mid)<.068f)hi=mid;else lo=mid;
                    }
                    scale=lo;
                }
                grid[i,j]=new(x*scale,0,z*scale);
            }
            Span<Vector3> corners=stackalloc Vector3[4];
            for(int j=0;j<rows;j++)for(int i=0;i<columns;i++){
                corners[0]=grid[i,j];corners[1]=grid[i+1,j];
                corners[2]=grid[i+1,j+1];corners[3]=grid[i,j+1];
                var centre=(corners[0]+corners[1]+corners[2]+corners[3])*.25f;
                // Bake tone and level into the existing colour channel. A low
                // flag holds water longer than the one beside it.
                float level=rng.NextSingle(),y=.079f+.005f*level;
                var tint=new Color(.81f+Offset(.13f),level,.5f+Offset(.38f));
                int cap=Add(centre+Y*y,Y,new(1,1),tint);
                for(int k=0;k<8;k++){
                    int c=k/2,next=(c+((k&1)==0?3:1))&3;
                    var q=corners[c].Lerp(corners[next],.113f+Offset(.068f));
                    var inward=(centre-q).Normalized();
                    var foot=q+inward*(.009f+Offset(.003f));
                    Add(foot+Y*.064f,(Y-inward*.94f).Normalized(),new(1,.04f),tint);
                    Add(foot+inward*(.012f+Offset(.004f))+Y*y,Y,new(1,1),tint);
                }
                for(int k=0;k<8;k++){
                    int a=cap+1+2*k,b=cap+1+2*((k+1)%8);
                    Face(cap,a+1,b+1,Y);
                    Face(a,b,b+1,Y);Face(a,b+1,a+1,Y);
                }
            }
        }

        // Sample the undisturbed carriageway, including diagonal joins. Only
        // put relief on supported points. The existing surface fills joints.
        public void Dress(int mask,bool paved,int pattern)
        {
            int original=indices.Count;
            float Height(float x,float z){
                for(int i=0;i<original;i+=3){
                    var a=pos[indices[i]];
                    var u=pos[indices[i+1]]-a;
                    var v=pos[indices[i+2]]-a;
                    float det=u.X*v.Z-v.X*u.Z;
                    if(Abs(det)<.000001f)continue;
                    float r=((x-a.X)*v.Z-(z-a.Z)*v.X)/det;
                    float s=((z-a.Z)*u.X-(x-a.X)*u.Z)/det;
                    if(r>=-.00001f&&s>=-.00001f&&r+s<=1.00001f)return a.Y+r*u.Y+s*v.Y;
                }
                return -.12f;
            }
            if(pattern>=0)Flagstones(mask,pattern,Height);
            else if(paved){
                // Three by six staggered courses per metre. Half stones
                // meet their other half flush across the boundary of a cell.
                for(int row=0;row<6;row++)for(int k=0;k<4;k++){
                    float a=(k-(row%2)*.5f)/3-.5f,b=a+1/3f;
                    if(a>=.499f)continue;
                    float back=row/6f-.5f,front=(row+1)/6f-.5f;
                    bool cutL=a<-.51f&&(mask&W)!=0,cutR=b>.51f&&(mask&E)!=0;
                    a=Max(-.5f,a);b=Min(.5f,b);
                    float left=a+(cutL?0:.004f),right=b-(cutR?0:.004f);
                    if(Min(Min(Height(left,back),Height(right,back)),
                        Min(Height(left,front),Height(right,front)))<.056f)continue;
                    int first=pos.Count;
                    for(int i=0;i<4;i++){
                        bool upper=i>=2,positive=i==1||i==2;
                        float x=positive?right:left,z=upper?front-.004f:back+.004f;
                        float dx=(positive?cutR:cutL)?0:positive?-1:1;
                        float dz=upper?-1:1;
                        float h=Height(x,z);
                        var rise=new Vector3(dx,0,dz);
                        var deep=new Vector3(x,h-.004f,z);
                        var top=deep+rise*.008f;
                        top.Y=Height(top.X,top.Z)+.0065f;
                        Add(deep,(Y-rise*.86f).Normalized(),new(1,.21f),Colors.White);
                        Add(top,Y,new(1,1),Colors.White);
                    }
                    Face(first+1,first+3,first+5,Y);Face(first+1,first+5,first+7,Y);
                    for(int i=0;i<4;i++){
                        if(i==1&&cutR||i==3&&cutL)continue;
                        int j=first+i*2,l=first+2*((i+1)%4);
                        Face(j,l,l+1,Y);Face(j,l+1,j+1,Y);
                    }
                }
            }
            // Rounded chippings nest down into the sloped part of the bank.
            var rng=new Random(14578+mask*733);
            for(int i=0;i<53;i++){
                float x=rng.NextSingle()-.5f,z=rng.NextSingle()-.5f;
                float floor=Height(x,z);
                if(floor<.009f||floor>(paved?.052f:.0745f))continue;
                float size=.009f+.012f*rng.NextSingle();
                float lift=size*(.35f+.29f*rng.NextSingle());
                var c=Colors.White.Lerp(new Color("988978"),rng.NextSingle());
                int tip=Add(new(x,floor+lift,z),Y,new(.51f,-1),c);
                for(int j=0;j<5;j++){
                    float a=i*2.319f+j*Tau/5;
                    var d=new Vector3(Cos(a),0,Sin(a));
                    var p=new Vector3(x,floor-.006f,z)+d*(size*(.84f+.23f*rng.NextSingle()));
                    Add(p,(Y*.49f+d).Normalized(),new(.47f,-1),c.Darkened(.37f));
                }
                for(int j=0;j<5;j++)Face(tip,tip+j+1,tip+1+(j+1)%5,Y);
            }
        }
        public ArrayMesh Bake(Material material)
        {
            using var a=new Godot.Collections.Array();
            a.Resize((int)Mesh.ArrayType.Max);
            a[(int)Mesh.ArrayType.Vertex]=pos.ToArray();
            a[(int)Mesh.ArrayType.Normal]=normal.ToArray();
            a[(int)Mesh.ArrayType.TexUV]=uv.ToArray();
            a[(int)Mesh.ArrayType.Color]=colors.ToArray();
            a[(int)Mesh.ArrayType.Index]=indices.ToArray();
            var mesh=new ArrayMesh();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,a);
            mesh.SurfaceSetMaterial(0,material);
            return mesh;
        }
    }

    // Work in the square between four neighbouring cell centres. Split it among
    // occupied centres on the perpendicular bisectors. This also covers a pure
    // diagonal without leaving a corner-sized hole or overlapping another tile.
    static ArrayMesh Road(int mask,bool paved,int pattern=-1)
    {
        var g=new Geometry();
        bool Has(int bit)=>(mask&bit)!=0;
        int P(Vector3 p)=>g.Add(p+Y*.075f,Y,new(1,0),Colors.White);
        int middle=P(Vector3.Zero);
        void Fill(int a,int b)=>g.Face(middle,a,b,Y);
        // Flat walking surface, a lightly rounded shoulder and a soft earth bank.
        void Edge(int steps,Func<float,float,Vector3> curve,Vector3? seam=null)
        {
            int prev=0;
            for(int i=0;i<=steps;i++){
                float t=(float)i/steps;
                var top=curve(t,.324f);
                var edge=curve(t,.478f);
                var outwards=(edge-top).Normalized();
                int a=P(top);
                g.Add(curve(t,.406f)+Y*.057f,(Y+outwards*.41f).Normalized(),new(.79f,0),Colors.White);
                g.Add(edge-Y*.005f,(Y+outwards*.88f).Normalized(),new(0,0),Colors.White);
                if(i!=0){
                    Fill(prev,a);
                    for(int j=0;j<2;j++){
                        g.Face(prev+j,a+j,a+j+1,Y);
                        g.Face(prev+j,a+j+1,prev+j+1,Y);
                    }
                }
                prev=a;
            }
            if(seam.HasValue)Fill(prev,P(seam.Value));
        }
        // Both quadrants touching one open side must pick the same end radius.
        // Widen the mouth for a diagonal continuation, tapering back into the run.
        float Width(int side)=>side switch{
            N=>Has(NE)&&!Has(E)||Has(NW)&&!Has(W)?1.26f:1,
            E=>Has(NE)&&!Has(N)||Has(SE)&&!Has(S)?1.26f:1,
            S=>Has(SE)&&!Has(E)||Has(SW)&&!Has(W)?1.26f:1,
            _=>Has(NW)&&!Has(N)||Has(SW)&&!Has(S)?1.26f:1
        };
        void Quarter(Vector3 u,Vector3 v,int along,int across,int corner)
        {
            var cross=(u+v)*.5f;
            if(Has(along)&&Has(across)){
                int c=P(cross);Fill(P(.5f*u),c);Fill(c,P(.5f*v));return;
            }
            if(Has(across)){(u,v)=(v,u);(along,across)=(across,along);}
            float w=Width(across);
            if(Has(along)){
                if(!Has(corner)){
                    Edge(4,(t,r)=>u*(t*.5f)+v*(r*Mathf.Lerp(w,1,t*t*(3-2*t))),u*.5f);
                }else{
                    // Three occupied corners. Turn round the fourth in two mirrored arcs.
                    Edge(4,(t,r)=>{
                        float radius=1-r*Mathf.Lerp(w,1,t*t*(3-2*t));
                        float a=t*PI*.25f;
                        return v+(u*Sin(a)-v*Cos(a))*radius;
                    },cross);
                    Fill(P(cross),P(.5f*u));
                }
            }else if(Has(corner)){
                // Across the diagonal bisector, both halves meet at identical elevations.
                void Bridge(Vector3 a,Vector3 b)=>Edge(4,(t,r)=>{
                    float d=r*HalfRoot;
                    return a*((.5f-d)*t)+b*Mathf.Lerp(r*1.26f,.5f+d,t);
                },cross);
                Bridge(u,v);Bridge(v,u);
            }else{
                float h=Width(along);
                if(w>1&&h>1)
                    Edge(5,(t,r)=>u*(h*r*(1-t))+v*(w*r*t));
                else
                    Edge(6,(t,r)=>u*(h*r*Cos(t*PI*.5f))+v*(w*r*Sin(t*PI*.5f)));
            }
        }
        Quarter(X,-Z,E,N,NE);Quarter(X,Z,E,S,SE);
        Quarter(-X,Z,W,S,SW);Quarter(-X,-Z,W,N,NW);
        g.Dress(mask,paved,pattern);
        return g.Bake(stone??=GravelMaterial());
    }

    // The texture and the small lateral deviations depend on world metres,
    // including at seams. Avoid a random texture reset on each metre of road.
    const string RoadShader = """
        shader_type spatial;
        render_mode diffuse_burley;
        """+WindField.Imprint+"\n"+BloomAtmosphere.Code+"\n"+WaterLight.Code+"\n"+GardenReflection.Cast+"""
        uniform sampler2D pebbles : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform bool paving = false;
        uniform bool square = false;
        #ifdef SEALED
        global uniform float bp_detail;
        uniform sampler2D flags_colour : repeat_enable,filter_linear_mipmap_anisotropic;
        uniform sampler2D flags_normal : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_rough : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_occlusion : repeat_enable,filter_linear_mipmap;
        uniform sampler2D flags_relief : repeat_enable,filter_linear_mipmap;
        #else
        uniform sampler2D living_soil : filter_linear,repeat_disable;
        uniform sampler2D road_relief : repeat_enable,filter_linear_mipmap;
        uniform sampler2D road_occlusion : repeat_enable,filter_linear_mipmap;
        uniform sampler2D road_colour : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D road_normal : repeat_enable, filter_linear_mipmap_anisotropic;
        uniform sampler2D road_rough : repeat_enable, filter_linear_mipmap;
        #endif
        varying vec2 ground;
        float depression(vec2 p){
            vec2 grid=floor(p);
            vec2 t=fract(p);
            t=t*t*(3.-2.*t);
            vec4 bed=fract(sin(dot(grid,vec2(57.21,86.33))+vec4(0.,57.21,86.33,143.54))*7541.71);
            return mix(mix(bed.x,bed.y,t.x),mix(bed.z,bed.w,t.x),t.y);
        }
        void vertex() {
            vec2 p=(MODEL_MATRIX*vec4(VERTEX,1.)).xz;
            vec2 drift=.014*sin(p.yx*6.8+p*3.1)+.009*sin(p*16.1-p.yx*8.6);
            VERTEX.xz+=drift*(1.-UV.x);
            ground=p+drift*(1.-UV.x);
        }
        void fragment() {
            vec4 climate=climate_at(ground);
            float moisture=retained_water(climate,bp_air.y);
            vec3 gravel=texture(pebbles,ground*.275).rgb;
            vec3 dust=texture(pebbles,mat2(vec2(.061,.047),vec2(-.047,.061))*ground).rgb;
            float fleck=.31*(dust.r-.5)+.39*(gravel.g-gravel.b);
            float light=.98+.049*sin(ground.x*2.7+sin(ground.y*2.4))+.034*sin(ground.y*4.6);
            vec3 c=mix(vec3(.39,.306,.209),vec3(.61,.529,.421),
                       smoothstep(.01,.95,UV.x+fleck));
            c *= light*(1.+.65*(gravel.r-.5)+.18*(dust.r-.5));
            float groove=0.;
            float hollows=0.;
            float pore=1.;
            vec2 slope=vec2(0.);
            float grit=gravel.g;
            #ifdef SEALED
            if(paving){
                // UV.y is the real joint, bevel and crown, including at a bend.
                // Project the moss and wet margins in world metres in the same
                // pass. No extra decal nodes per metre or bleed onto shoes.
                float cover=smoothstep(.37,.91,UV.x)*step(-.1,UV.y);
                float face=smoothstep(.09,.95,UV.y);
                groove=cover*(1.-face);
                vec2 aligned=ground*.47+.009*(dust.gb-.5);
                float relief=texture(flags_relief,aligned).r;
                pore=texture(flags_occlusion,aligned).r;
                grit=texture(flags_rough,aligned).r;
                slope=(texture(flags_normal,aligned).rg*2.-1.)*cover;
                vec3 rock=texture(flags_colour,aligned).rgb*vec3(.91,1.012,1.173);
                rock*=light*(.64+.44*COLOR.r)*(.74+.29*pore);
                rock.rb+=vec2(.048,-.045)*(COLOR.b-.5);
                float shelter=.43*climate.b+.21*climate.r-.18*climate.g;
                float bed=depression(ground*1.27+.28*dust.gb);
                float flecks=gravel.g-gravel.b;
                float near_detail=1.-smoothstep(4.+bp_detail,10.+6.*bp_detail,length(VERTEX));
                if(bp_detail>.5&&near_detail>.01){
                    vec2 thread=texture(pebbles,ground*1.8).gb-.5;
                    flecks+=near_detail*(thread.x-thread.y)*.71;
                }
                float moss=smoothstep(.38,.82,bed*.62+shelter+.44*flecks+.13*moisture);
                moss*=max(groove,.69*(1.-smoothstep(.08,.59,UV.x)));
                vec3 tuft=mix(vec3(.129,.166,.064),vec3(.336,.39,.148),clamp(.42+flecks,0.,1.));
                vec3 seam=vec3(.226,.193,.151)*(.8+.34*gravel.r);
                c=mix(c,mix(seam,rock,face),cover);
                c=mix(c,tuft*(1.-.21*moisture),moss);
                grit=mix(grit,.96,moss);
                // A low stone and a sheltered hollow retain the last water.
                hollows=cover*((.5-COLOR.g)*.125*face+.16*(bed-.5)
                        +clamp((.62-relief)*.68,-.042,.059))-.05*moss;
            }
            if(square){
                // One two-metre scan across all public tiles, including the batch.
                // Water gathers between rounded stones, leaving the crowns exposed.
                vec2 st=ground*.5;
                float height=texture(flags_relief,st).r;
                vec3 ray=mat3(INV_VIEW_MATRIX)*VIEW;
                st+=ray.xz*(height-.48)*.011*(1.-smoothstep(4.,24.,length(VERTEX)));
                float cover=smoothstep(.04,.64,UV.x+.051*fleck);
                groove=(1.-smoothstep(.26,.65,texture(flags_relief,st).r))*cover;
                vec3 stone=texture(flags_colour,st).rgb*vec3(1.082,1.043,.997);
                stone*=light*(.63+.37*texture(flags_occlusion,st).r);
                stone*=1.-groove*(.12+moisture*.22);
                c=mix(c,stone,cover);
                slope=mix(slope,texture(flags_normal,st).rg*2.-1.,cover);
                grit=mix(grit,texture(flags_rough,st).r,cover);
            }
            #else
            // The scan continues over tile boundaries. Use a gentle domain
            // warp at pasture scale, never a fresh rotation on each segment.
            vec2 uv=ground*.473+.018*sin(ground.yx*1.73+sin(ground*1.217))+.006*(dust.rg-.5);
            vec3 sight=mat3(INV_VIEW_MATRIX)*VIEW;
            float reach=1.-smoothstep(4.,24.,length(VERTEX));
            float crest=texture(road_relief,uv).r;
            uv+=sight.xz*(crest-.423)*.024*reach;
            float height=texture(road_relief,uv).r;
            vec3 soil=texture(road_colour,uv).rgb;
            slope=texture(road_normal,uv).rg*2.-1.;
            grit=texture(road_rough,uv).r;
            pore=texture(road_occlusion,uv).r;
            float shoulder_weight=1.-smoothstep(.055,.81,UV.x+fleck+.39*(height-.43));
            hollows=clamp((.423-height)*.41+(.937-pore)*.21,-.117,.125);
            float grit_light=light*(.866+.27*dust.r+.18*(gravel.r-.5));
            vec3 clay=soil*vec3(1.039,1.128,1.207)*grit_light;
            clay*=clamp(.97+.62*(pore-.9)+.55*(height-.428),.41,1.28);
            c=mix(clay,c,.097);
            c*=mix(vec3(1.),vec3(.69,.66,.59),shoulder_weight);
            if(max(abs(ground.x),abs(ground.y))<36.){
                vec4 age=texture(living_soil,ground/72.+.5);
                float shoulder=1.-smoothstep(.32,.96,UV.x);
                float green=age.r*(.36+.64*shoulder)*(1.-age.a);
                c=mix(c,vec3(.161,.262,.09)*(.57+.83*gravel.g),smoothstep(.08,.79,green+gravel.r*.12));
                c*=1.-age.a*.16;
            }
            #endif
            float chip=step(UV.y,-.5);
            c*=mix(vec3(1.),COLOR.rgb,chip);
            // Water fills shallow hollows before covering the crowns. The same
            // surface remains visible as it drains, even when the camera moves.
            float pool=0.;
            float depth=0.;
            float edge_wet=0.;
            if(moisture>.34){
                // Wide depressions cross joints. Fine gravel splits the receding edge.
                vec2 patch=ground+(dust.gb-.5)*.24;
                float basin=.48*depression(patch*1.16)+.28*depression(ground*3.23)
                           +.161*depression(ground*9.3)+.079*gravel.r;
                // A compacted crown and pinholes around larger aggregate split
                // the reflected sky into connected puddles along the shoulders.
                float crown=smoothstep(.57,.98,UV.x);
                float voids=gravel.g-gravel.r+.5*(dust.b-dust.g);
                basin+=.097*(grit-.61)+.058*voids-.066*crown;
                basin-=.15*(1.-smoothstep(.06,.38,UV.x));
                // Compacted earth holds a connected film after a shower.
                    // Inlaid stone drains along the seams before the raised faces.
                    float compact=smoothstep(.35,.76,moisture)*smoothstep(.11,.61,UV.x);
                    float seams=paving?1.-smoothstep(.11,.91,UV.y):groove;
                    depth=basin-(1.042-.681*moisture)+.088*seams+hollows+.052*(gravel.g-gravel.r)
                        +compact*(square?.014:paving?.042:.047);
                float fill=smoothstep(.34,.69,moisture);
                pool=fill*smoothstep(-.008,.029,depth);
                edge_wet=fill*(1.-smoothstep(.005,.074,abs(depth)));
            }
            float incline=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
            pool*=smoothstep(.96,.998,incline)*(1.-bp_weather.z)*(1.-chip);
            if(paving)pool*=smoothstep(.32,.89,UV.x);
            if(square)pool*=.53+.47*groove;
            if(pool>.01&&bp_weather.y>.01){
                vec2 d=fract(ground*2.76)-.5;
                float age=fract(bp_wind.w*1.53+dust.g*4.17);
                float ring=length(d)-.39*age;
                slope+=d*(cos(97.*ring)*(1.-smoothstep(.01,.076,abs(ring))))*(1.-age)*pool*bp_weather.y;
            }
            c*=1.-moisture*((paving||square)?.17:.29);
            c=mix(c,vec3(.786,.813,.84),bp_weather.z*smoothstep(.32,.61,dust.r+.15*gravel.r)*.86);
            c*=1.-.27*pool-.165*edge_wet;
            c=mix(c,vec3(.632,.709,.743),bp_air.z*(.25+.51*pool));
            if(length(VERTEX)<22.&&(moisture>.35||bp_weather.z>.01)){
                float mark=print_mask(ground,bp_wind.w)*(1.-smoothstep(13.,22.,length(VERTEX)));
                c*=1.-mark*max(smoothstep(.35,.78,moisture)*.39,bp_weather.z*.49);
                pool*=1.-.86*mark;
                grit=mix(grit,.44,mark);
            }
            if(pool>.004&&bp_reflections>.5){
                vec3 surface=(INV_VIEW_MATRIX*vec4(VERTEX,1.)).xyz;
                vec3 look=mat3(INV_VIEW_MATRIX)*VIEW;
                vec2 ripple=capillary(ground)*(.083+.41*bp_weather.y)*(1.-bp_air.z);
                vec2 bend=mix(.079*slope,.018*slope,pool)+ripple;
                vec3 n=normalize(vec3(bend.x,1.,-bend.y));
                vec3 ray=reflect(-look,n);
                float fresnel=pow(1.-clamp(dot(n,look),0.,1.),4.);
                vec3 sky=atmosphere(ray);
                sky*=mix(vec3(.773,.913,1.023),vec3(1.),bp_weather.w);
                if(length(VERTEX)<39.)sky=garden_mirror(surface,ray,sky);
                float reflection=pool*min(.917,.208+.407*fresnel+.574*smoothstep(.012,.221,depth))*(1.-.65*bp_air.z);
                #if CURRENT_RENDERER == RENDERER_FORWARD_PLUS
                // High reflection settings also enable SSR on this opaque
                // surface. Keep some sky for objects outside the viewport.
                if(paving&&bp_reflections>1.5)reflection*=.56;
                #endif
                EMISSION=(OUTPUT_IS_SRGB?sky:pow(sky,vec3(2.2)))*reflection;
                c*=1.-.89*reflection;
                c+=vec3(.186,.134,.067)*edge_wet*moisture*max(0.,dot(n,bp_light.xyz));
            }
            ALBEDO=OUTPUT_IS_SRGB?c:pow(c,vec3(2.2));
            AO=mix(pore,1.,pool);
            SPECULAR=.125+.12*moisture+(paving?.27:.22)*pool;
            ROUGHNESS=mix(.48+.43*grit-.14*moisture-.13*edge_wet,.084+.33*bp_air.z,pool);
            NORMAL=normalize(NORMAL+(VIEW_MATRIX*vec4(slope.x,0.,-slope.y,0.)).xyz*.62*(1.-pool*.84));
        }
        """;
    static Texture2D Repeat(byte[] pixels,int size)
    {
        using var img=Image.CreateFromData(size,size,false,Image.Format.Rgba8,pixels);
        img.GenerateMipmaps();
        return ImageTexture.CreateFromImage(img);
    }
    // Keep the sampler sets for aggregate and dressed stone disjoint.
    // Even Compatibility has room for both occlusion and height this way.
    static Shader? pavement;
    static ShaderMaterial PavedSurface()
    {
        var mat=new ShaderMaterial{Shader=pavement??=new Shader{Code="#define SEALED\n"+RoadShader}};
        WindField.BindGround(mat);
        GardenReflection.Bind(mat);
        WorldView.MirrorSky(mat);
        BloomAtmosphere.Bind(mat);
        mat.SetShaderParameter("pebbles",stone!.GetShaderParameter("pebbles"));
        return mat;
    }
    internal static bool GravelDetail(int size){
        var mat=stone??=GravelMaterial();
        return mat.GetShaderParameter("road_colour").As<Texture2D>()?.GetWidth()==size&&
            mat.GetShaderParameter("road_normal").As<Texture2D>()?.GetWidth()==size&&
            mat.GetShaderParameter("road_occlusion").As<Texture2D>()?.GetWidth()==1024&&
            mat.GetShaderParameter("road_relief").As<Texture2D>()?.GetWidth()==1024;
    }
    static ShaderMaterial GravelMaterial()
    {
        const int n=512;
        var rng=new Random(5119);
        byte[] data=new byte[n*n*4];
        for(int p=0;p<data.Length;p+=4){
            for(int j=0;j<3;j++)data[p+j]=(byte)rng.Next(101,155);
            data[p+3]=255;
        }
        // Rounded pebbles with gently tilted normals and darker, partially buried rims.
        for(int k=0;k<11000;k++){
            int x=rng.Next(n),y=rng.Next(n);
            float radius=1.1f+3.1f*rng.NextSingle(),tilt=rng.NextSingle()-.5f;
            int value=rng.Next(78,195);
            for(int j=-5;j<=5;j++)for(int i=-5;i<=5;i++){
                float a=(i+j*tilt)/radius,b=1.33f*j/radius,r=a*a+b*b;
                if(r>1)continue;
                int p=(((y+j)&(n-1))*n+((x+i)&(n-1)))*4;
                data[p]=(byte)(value-22*b-26*r);
                data[p+1]=(byte)(128+85*a);
                data[p+2]=(byte)(128+85*b);
            }
        }
        var mat=new ShaderMaterial{Shader=new Shader{Code=RoadShader}};
        WindField.BindGround(mat);
        GardenReflection.Bind(mat);
        WorldView.MirrorSky(mat);
        Haven.Road(mat);
        BloomAtmosphere.Bind(mat);
        mat.SetShaderParameter("living_soil",WindField.Soil());
        mat.SetShaderParameter("pebbles",Repeat(data,n));
        return mat;
    }

    static ShaderMaterial Oak()
    {
        var oakSurface=new ShaderMaterial{Shader=new Shader{Code="""
            shader_type spatial;
            render_mode diffuse_burley, specular_schlick_ggx;
            global uniform vec4 bp_weather;
            global uniform vec4 bp_air;
            uniform sampler2D wood_colour : repeat_enable,filter_linear_mipmap_anisotropic;
            uniform sampler2D wood_normal : repeat_enable,filter_linear_mipmap_anisotropic;
            uniform sampler2D wood_rough : repeat_enable,filter_linear_mipmap;
            """+SurfaceSet.Detail+"""
            varying float level;
            void vertex(){
                level=VERTEX.y;
                UV+=fract(MODEL_MATRIX[3].xz*vec2(.738,.411));
            }
            void fragment(){
                float bolt=1.-smoothstep(.018,.064,abs(COLOR.r-COLOR.b));
                float above=clamp(dot(NORMAL,VIEW_MATRIX[1].xyz),0.,1.);
                float base=1.-smoothstep(.025,.25,level);
                vec2 uv=UV*vec2(.81,.93);
                vec3 grain=clamp(texture(wood_colour,uv).rgb/vec3(.417,.383,.341),vec3(.19),vec3(1.71));
                float grain_rough=texture(wood_rough,uv).r;
                float film=bp_air.y*(.36+.44*above+.17*base);
                vec3 albedo=COLOR.rgb*mix(vec3(1.),grain,.79*(1.-bolt))*(1.-base*.23);
                albedo*=1.-(.37-.28*bolt)*film;
                albedo=mix(albedo,vec3(.794,.822,.883),above*bp_weather.z*.86);
                ALBEDO=OUTPUT_IS_SRGB?albedo:pow(albedo,vec3(2.2));
                METALLIC=.61*bolt;
                ROUGHNESS=mix(.37+.52*grain_rough,.42,bolt)-film*(.21+.12*above);
                SPECULAR=.21+.13*film+.17*bolt;
                vec2 slope=texture(wood_normal,uv).rg*2.-1.;
                NORMAL=surface_normal(VERTEX,NORMAL,uv,slope,(1.-bolt)*.79*detail_weight(length(VERTEX)));
            }
            """}};
        Haven.Bind(Haven.Id("Holz"),oakSurface,"wood");
        return oakSurface;
    }

    static ArrayMesh Rail(int mask,int dir)
    {
        var g=new Geometry();
        Color wood=new("ae8157"),rail=new("996441"),cap=new("775038"),steel=new("444445");
        void Panel(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint,Vector3 facing)
        {
            var normal=(b-a).Cross(d-a).Normalized();
            if(normal.Dot(facing)<0)normal=-normal;
            float length=a.DistanceTo(b),height=a.DistanceTo(d);
            int i=g.Add(a,normal,Vector2.Zero,tint.Darkened(.08f));
            g.Add(b,normal,new(length,0),tint.Darkened(.08f));
            g.Add(c,normal,new(length,height),tint);
            g.Add(d,normal,new(0,height),tint);
            g.Face(i,i+1,i+2,normal);g.Face(i,i+2,i+3,normal);
        }
        void Post(Vector3 p)
        {
            float h=1.045f;
            foreach(var axis in new[]{X,Z,-X,-Z}){
                var edge=axis.Cross(Y);
                Vector3 A(float w,float y,float side)=>p+axis*w+edge*(side*w)+y*Y;
                Panel(A(.067f,0,-1),A(.067f,h,-1),A(.067f,h,1),A(.067f,0,1),wood,axis);
                Panel(A(.074f,h,-1),A(.074f,h,1),A(.074f,h+.034f,1),A(.074f,h+.034f,-1),cap,axis);
                Panel(A(.074f,h+.034f,-1),A(.074f,h+.034f,1),A(.012f,h+.083f,1),
                    A(.012f,h+.083f,-1),rail,Y);
                foreach(float y in new[]{.389f,.85f}){
                    var q=p+axis*.068f+Y*y;
                    Panel(q-edge*.013f,q+Y*.013f,q+edge*.013f,q-Y*.013f,steel,axis);
                }
            }
            var top=p+Y*(h+.083f);
            Panel(top-(X+Z)*.012f,top+(X-Z)*.012f,top+(X+Z)*.012f,top+(Z-X)*.012f,cap,Y);
        }
        // The beam remains open at each end. It either enters a solid post or
        // matches the facing half of the neighbour without a z-fighting end cap.
        void Span(Vector3 a,Vector3 b)
        {
            var side=(b-a).Normalized().Cross(Y)*.033f;
            var up=Y*.054f;
            foreach(float y in new[]{.389f,.85f}){
                var l=a+Y*y;var r=b+Y*y;
                Panel(l-side-up,r-side-up,r-side+up,l-side+up,rail,-side);
                Panel(l+side-up,r+side-up,r+side+up,l+side+up,rail,side);
                Panel(l-side+up,r-side+up,r+side+up,l+side+up,wood,Y);
                Panel(l-side-up,r-side-up,r+side-up,l+side-up,cap,-Y);
            }
        }
        if(mask==0){
            var end=((dir&1)==0?X:Z)*.421f;
            Post(-end);Post(end);Span(-end,end);
        }else{
            Post(Vector3.Zero);
            Vector3[] offsets=[-Z,X,Z,-X,X-Z,X+Z,Z-X,-X-Z];
            for(int i=0;i<8;i++)if((mask&(1<<i))!=0)Span(Vector3.Zero,offsets[i]*.5f);
        }
        return g.Bake(oak??=Oak());
    }
}
