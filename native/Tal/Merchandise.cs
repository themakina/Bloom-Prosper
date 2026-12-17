using Godot;
using static System.MathF;
namespace Tal;

public static partial class Architecture
{
    // One retail catalogue per process. Materials and meshes can be retained
    // across loads, while actual stock counts always belong to the new farm.
    static readonly Dictionary<string,ArrayMesh> assortment=[];
    static readonly Dictionary<(string,int),ArrayMesh> installations=[];
    static readonly Dictionary<CartSize,ArrayMesh> carts=[];
    static ArrayMesh? caster;
    internal static ArrayMesh Wheel()
    {
        if(caster!=null)return caster;
        var b=new Builder();
        b.Caster();
        return caster=b.Finish();
    }

    // The farm's illustrated crop cards also identify the packet in the
    // aisle, cart and dispatch stack. One extra printed face per seed type.
    static Shader? lithography;
    static readonly HashSet<string> drawings=["tomato","radish","carrot","lettuce","pumpkin","berry","lavender","sunflower"];
    static void PrintPacket(ArrayMesh mesh,string crop)
    {
        if(!drawings.Contains(crop))return;
        lithography??=new Shader{Code="""
            shader_type spatial;
            render_mode diffuse_burley;
            uniform sampler2D motif : source_color,filter_linear_mipmap_anisotropic,repeat_disable;
            void fragment(){
                vec2 page=UV*1.07-.035;
                vec4 ink=texture(motif,page);
                vec3 pulp=vec3(.923,.875,.763);
                float fleck=sin(dot(UV,vec2(71.,276.)))*sin(412.*UV.x);
                vec3 stock=OUTPUT_IS_SRGB?pulp:pow(pulp,vec3(2.2));
                ALBEDO=mix(stock,ink.rgb,.94*ink.a)*(.984+.016*fleck);
                ROUGHNESS=.74+.032*fleck;
                SPECULAR=.128;
            }
            """};
        var art=new ShaderMaterial{Shader=lithography,ResourceName="Saatbild "+crop};
        art.SetShaderParameter("motif",GD.Load<Texture2D>($"res://Art/{crop}.webp"));
        var front=new Batch();
        front.Add(new(-.082f,.199f,.004f),Z,new(0,0),Colors.White);
        front.Add(new(.082f,.199f,.004f),Z,new(1,0),Colors.White);
        front.Add(new(.082f,.035f,.004f),Z,new(1,1),Colors.White);
        front.Add(new(-.082f,.035f,.004f),Z,new(0,1),Colors.White);
        front.indices.AddRange([0,1,2,0,2,3]);
        front.Attach(mesh,Coat.Linen);
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,art);
    }

    sealed partial class Builder
    {
        public void Caster()
        {
            Turn(-X*.029f,X*.029f,.078f,.078f,new("283236"),Coat.Iron,16);
            Turn(-X*.032f,X*.032f,.054f,.054f,silver,Coat.Iron,12);
            Turn(-X*.038f,X*.038f,.018f,.018f,graphite,Coat.Iron,10);
            for(int k=0;k<4;k++){
                float a=k*Mathf.Pi*.5f;
                var axle=Y*Cos(a)+Z*Sin(a);
                var p=axle*.036f;
                Turn(p-X*.033f,p+X*.033f,.009f,.009f,k==0?saffron:iron,Coat.Iron,5);
            }
        }

        // Sewn, pinched shoulders and a reinforced base. A section of the seam
        // is left turned out. Use the pack volume to distinguish feed from soil.
        void Sack(SupplyItem item)
        {
            bool soil=item.Kind==SupplyKind.Garten;
            Color baseTint=soil?new("276351"):new("c78443");
            float h=soil?.334f:.267f,w=soil?.102f:.091f;
            float heft=Math.Clamp(item.Shelf/24f,.33f,1);
            h*=.86f+.14f*heft;
            const int sides=12;
            Vector3 Point(int i,int j){
                float a=i*Mathf.Tau/sides;
                float r=j switch{0=>.83f,1=>1,2=>1.01f,3=>.88f,_=>.98f};
                float depth=j switch{0=>.72f,1=>.91f,2=>.86f,3=>.58f,_=>.053f};
                float y=j switch{0=>.001f,1=>h*.148f,2=>h*.654f,3=>h*.848f,_=>h*.96f};
                return new Vector3(w*r*Cos(a),y+(j==3?.007f*Sin(3*a):0),depth*w*Sin(a)+.007f*Sin(j*1.8f)+.005f*Sin(4*a+j*.747f));
            }
            for(int k=0;k<4;k++)for(int i=0;i<sides;i++){
                var a=Point(i,k);var b=Point(i+1,k);
                var c=Point(i+1,k+1);var d=Point(i,k+1);
                Panel(Coat.Linen,Tone(baseTint,1+.055f*Cos(i*1.4f)),(a+b)*new Vector3(1,0,1),a,b,c,d,.88f);
                if(k==1&&i<6){
                    var offset=(a+b)*new Vector3(.024f,0,.024f);
                    Panel(Coat.Linen,paper,offset,a.Lerp(d,.21f)+offset,b.Lerp(c,.21f)+offset,
                        b.Lerp(c,.87f)+offset,a.Lerp(d,.87f)+offset);
                }
            }
            // Folded paper sack, piping and sewn seam.
            for(int j=1;j<=6;j++)
                Box((j-3.5f)*w*.27f,h*.975f,.0139f,.015f,.003f,.002f,baseTint,Coat.Linen);
            Box(0,h*.973f,.005f,w*2,.018f,.016f,paper,Coat.Linen);
            Box(0,h*.985f,.014f,w*2,.004f,.002f,baseTint,Coat.Linen);
            // Print the mark on the same facets as the curved paper band.
            Vector3 Mark(float x,float y){
                float angle=Acos(Math.Clamp(x,-1,1))*sides/Mathf.Tau;
                int i=(int)angle;
                var a=Point(i,1);var b=Point(i+1,1);
                var c=Point(i+1,2);var d=Point(i,2);
                return a.Lerp(d,y).Lerp(b.Lerp(c,y),angle-i)+(a+b)*new Vector3(.024f,0,.024f)+Z*.0018f;
            }
            for(int i=-1;i<=1;i+=2){
                Panel(Coat.Linen,baseTint,Z,Mark(0,.42f),Mark(i*.44f,.689f),Mark(i*.173f,.473f),Mark(0,.37f));
                for(int j=0;j<2;j++){
                    float y=.729f+.061f*j;
                    float width=i*(.4f-.12f*j);
                    Panel(Coat.Linen,baseTint,Z,Mark(0,y),Mark(width,y),Mark(width,y+.025f),Mark(0,y+.025f));
                }
            }
            Panel(Coat.Linen,baseTint,Z,Mark(-.039f,.25f),Mark(.039f,.25f),Mark(.039f,.58f),Mark(-.039f,.58f));
        }

        void Packet(SupplyItem item)
        {
            string key=Valley.SeedOf(item.Key);
            bool bulk=item.Kind==SupplyKind.Großpackungen;
            var tint=new Color(key switch{
                "tomato"=>"cd402d","radish"=>"d24458","carrot"=>"f58b2e","beet"=>"8c3658",
                "berry"=>"cd2b44","chive"=>"9775af","lavender"=>"8a73b1","kohlrabi"=>"94b755",
                "pumpkin"=>"e57831","sunflower"=>"edaf26","bean"=>"639450","zucchini"=>"417050",
                "pea"=>"82ae39","lettuce"=>"7dab55","spinach"=>"457e55","chard"=>"b83f53",
                "kale"=>"3c7357","cucumber"=>"4d7d3b","onion"=>"c79a52","garlic"=>"b9ad97","lambslettuce"=>"6c9a48",
                "parsley"=>"3f8a3c","fennel"=>"9fbf6b","broccoli"=>"3f6e3a","watermelon"=>"d2464f","broadbean"=>"8fa35a",
                "potato"=>"a87f4a","celery"=>"b5b47a","mint"=>"4fa585",_=>"4e984e"});
            float d=bulk?.143f:.034f;
            Box(0,.133f,-d*.5f,.175f,.264f,d,bulk?new("b89363"):paper,Coat.Linen);
            Box(0,.262f,-d*.5f,.18f,.024f,d+.003f,Tone(paper,.92f),Coat.Linen);
            Box(0,.231f,.002f,.176f,.049f,.004f,fir,Coat.Linen);
            Box(0,.015f,.003f,.176f,.023f,.005f,tint,Coat.Linen);
            // A folded seal, two registration bars and a hanging slot.
            Box(0,.259f,.005f,.036f,.009f,.004f,graphite,Coat.Linen);
            for(int j=0;j<3;j++)
                Box(-.013f*j,.229f+.012f*j,.005f,.115f-.026f*j,.0043f,.002f,paper,Coat.Linen);
            if(drawings.Contains(key))return;
            // Draw the varietal vignette as coloured faces in the pack surface.
            var mid=new Vector3(0,.116f,.006f);
            for(int k=0;k<12;k++){
                float a=Mathf.Tau*k/12,b=Mathf.Tau*(k+1)/12;
                float R(float z)=>key switch{
                    "sunflower" or "chive"=>.049f+.016f*Cos(6*z),
                    "carrot" or "berry" or "radish"=>.049f+.011f*Sin(z),
                    "bean" or "pea" or "zucchini"=>.045f+.021f*Sin(2*z),
                    _=>.054f+.004f*Sin(4*z)};
                Panel(Coat.Linen,Tone(tint,.88f+.19f*Sin(a)),Z,mid,
                    mid+(X*Cos(a)+Y*Sin(a))*R(a),mid+(X*Cos(b)+Y*Sin(b))*R(b));
            }
            Panel(Coat.Linen,new("518340"),Z,new(-.014f,.159f,.008f),new(.046f,.196f,.008f),new(.036f,.168f,.008f));
            Panel(Coat.Linen,new("80a94b"),Z,new(.013f,.16f,.009f),new(-.025f,.193f,.009f),new(-.041f,.189f,.009f));
            if(key=="sunflower")Turn(mid,mid+Z*.004f,.031f,.031f,old,Coat.Linen,9);

        }

        void Jar(string name)
        {
            bool juice=name=="pack.saft";
            float h=juice?.266f:name=="pack.klein"?.122f:.186f;
            float r=juice?.052f:name=="pack.klein"?.049f:.069f;
            float neck=juice?.026f:r*.91f;
            var pale=new Color("b3daca");
            Turn(Y*.004f,Y*(h*.77f),r,r,pale,Coat.Glass,12);
            Turn(Y*(h*.77f),Y*(h*.95f),r,neck,pale,Coat.Glass,12);
            Turn(Y*(h*.95f),Y*h,neck,neck,pale,Coat.Glass,12);
            Turn(Y*h,Y*(h+.019f),neck+.004f,neck+.004f,juice?fir:brass,Coat.Iron,12);
            Turn(Y*(h*.26f),Y*(h*.58f),r+.001f,r+.001f,paper,Coat.Linen,12);
            Box(0,h*.46f,r+.001f,r*.84f,h*.066f,.004f,fir,Coat.Linen);
        }

        bool Technical(string key)
        {
            switch(key){
                case "netz.speicher":
                    Turn(Y*.012f,Y*.26f,.095f,.098f,fir,Coat.Iron,12);
                    foreach(float y in new[]{.023f,.183f,.26f})Turn(Y*y,Y*(y+.014f),.104f,.104f,graphite,Coat.Iron,12);
                    Turn(new(0,.071f,.078f),new(0,.071f,.128f),.016f,.015f,brass);
                    Turn(Y*.274f,Y*.301f,.038f,.038f,silver);
                    return true;
                case "modul.dach":
                    for(int k=0;k<4;k++){
                        Box(0,.014f+k*.031f,0,.201f,.028f,.278f,iron,Coat.Iron);
                        for(int i=-1;i<=1;i++)Box(i*.079f,.029f+k*.031f,0,.018f,.026f,.28f,silver,Coat.Iron);
                    }
                    return true;
                case "modul.luft":
                    Box(0,.135f,-.011f,.203f,.27f,.127f,iron,Coat.Iron);
                    for(int k=0;k<8;k++)Box(0,.046f+.025f*k,.061f,.17f,.011f,.039f,silver,Coat.Iron);
                    return true;
                case "modul.tor":
                    for(int i=-2;i<=2;i++)Box(i*.039f,.165f,0,.037f,.331f,.108f,Vary(oak));
                    for(int i=-1;i<=1;i+=2)Box(0,.166f+i*.11f,.057f,.197f,.019f,.018f,iron,Coat.Iron);
                    return true;
                case "stoff.stahl":
                    for(int i=-1;i<=1;i+=2)for(int k=0;k<3;k++){
                        float h=.039f+k*.081f,x=i*.048f;
                        foreach(int j in new[]{-1,1})Box(x,h+j*.032f,0,.092f,.012f,.276f,silver,Coat.Iron);
                        Box(x,h,0,.014f,.068f,.276f,graphite,Coat.Iron);
                    }
                    return true;
                case "lamp":
                    Turn(Vector3.Zero,Y*.038f,.092f,.061f,iron);
                    Turn(Y*.038f,Y*.213f,.052f,.058f,new("ffecbd"),Coat.Glass,9);
                    Turn(Y*.214f,Y*.273f,.088f,.014f,fir);
                    for(int i=-1;i<=1;i+=2)Box(.056f*i,.132f,0,.008f,.2f,.011f,iron,Coat.Iron);
                    return true;
            }
            return false;
        }
    }
}
