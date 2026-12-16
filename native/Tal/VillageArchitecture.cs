using Godot;

namespace Tal;

public static partial class Architecture
{
    // Only the two emissive surfaces vary with the household. Tiles and walls are shared.
    internal sealed class Interior
    {
        readonly List<StandardMaterial3D> linen=[];
        readonly List<ShaderMaterial> glass=[];
        int last=-1;
        public float Level=>Math.Max(0,last)/64f;
        readonly Light3D spill;
        readonly float power;
        public Interior(MeshInstance3D house,float front){
            // Compatibility otherwise compiles a second set of scene shaders
            // when the first occupied house switches on a spot at dusk.
            // Reuse the street lights' path, with a small source at sill height.
            bool diffuse=RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility";
            spill=diffuse
                ?new OmniLight3D{OmniRange=2.28f,OmniAttenuation=1.28f,
                    Position=new(-.53f,1.34f,front+.385f)}
                :new SpotLight3D{SpotRange=2.89f,SpotAngle=46,SpotAttenuation=1.45f,
                    Position=new(-.53f,2.036f,front+.365f),RotationDegrees=new(-64,180,0)};
            power=diffuse?.88f:1.63f;
            spill.Name="Fensterschein";
            spill.LightColor=new("ffbe7d");
            spill.ShadowEnabled=false;
            spill.DistanceFadeEnabled=true;
            spill.DistanceFadeBegin=19;
            spill.DistanceFadeLength=9;
            spill.Visible=false;
            house.AddChild(spill);
            for(int i=0;i<house.Mesh.GetSurfaceCount();i++){
                if(house.Mesh.SurfaceGetMaterial(i) is ShaderMaterial window&&window.ResourceName=="Fenster"){
                    var pane=(ShaderMaterial)window.Duplicate();
                    WorldView.MirrorSky(pane);
                    pane.SetShaderParameter("lamp",0f);
                    house.SetSurfaceOverrideMaterial(i,pane);glass.Add(pane);
                    continue;
                }
                if(house.Mesh.SurfaceGetMaterial(i) is not StandardMaterial3D src||!src.EmissionEnabled)continue;
                var local=(StandardMaterial3D)src.Duplicate();
                local.EmissionEnergyMultiplier=0;
                house.SetSurfaceOverrideMaterial(i,local);
                linen.Add(local);
            }
        }
        public bool Spill=>spill.Visible;
        public void Set(bool home,float daylight,int quality){
            bool visible=quality>0&&home&&daylight<.5f;
            if(visible!=spill.Visible)spill.Visible=visible;
            int next=home?Mathf.RoundToInt((1-Mathf.SmoothStep(.025f,.51f,daylight))*64):0;
            if(last==next)return;
            last=next;
            spill.LightEnergy=Level*power;
            foreach(var p in linen)p.EmissionEnergyMultiplier=Level*.54f;
            foreach(var p in glass)p.SetShaderParameter("lamp",Level*.96f);
        }
    }

    internal static void Sign(Node3D model,string text,Vector3 position,float size,Color colour){
        model.AddChild(new Label3D{
            Text=text, Position=position, FontSize=60, PixelSize=size/60,
            Modulate=colour, OutlineSize=0, Shaded=true, DoubleSided=false,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off, VisibilityRangeEnd=38
        });
    }

    sealed partial class Builder
    {
        // Houses keep their old footprint, foundation centre and door. +Z is the street.
        public void VillageHouse(HouseForm form,int k){
            bool inn=form==HouseForm.Inn,small=form==HouseForm.Smallholding;
            bool brick=form==HouseForm.BrickGable,solar=form==HouseForm.Retrofit;
            float w=inn?7.04f:small?5.03f:brick?4.92f:5.12f;
            float d=small?3.51f:inn?4.19f:4.49f;
            float eave=inn?InnEave:brick?3.86f:solar?3.43f:HutEave;
            float rise=inn?InnRise:brick?2.61f:solar?1.84f:HutRise;
            Color wall=new(new[]{"e9dfc9","ede3d6","d9d3ba","f0e2b9","dde1db"}[k]);
            Color accent=new(new[]{"31544d","554b40","3e5261","7a3d37","516049"}[k]);
            Color clay=new((solar?new[]{"474a4a","673b30","414041","815242","545557"}:
                new[]{"ac5738","964535","824336","a95838","934538"})[k]);
            Color flowers=new(new[]{"cf3f51","e4b243","ce4752","d5789c","d93e44"}[k]);
            float ex=w/2,ez=d/2;
            Box(0,.15f,0,w+.082f,.37f,d+.09f,brick?new("625d57"):new("918c80"),Coat.Mineral);
            Box(0,.343f,0,w+.108f,.041f,d+.1f,new("c0baac"),Coat.Mineral);
            var coat=brick?Coat.Brick:small?Coat.Siding:Coat.Lime;
            if(small){
                wall=new(new[]{"963f2e","823327","9c4434","923a2c","873a31"}[k]);
                clay=new("615f55");
                accent=new("e8dfc9");
            }
            if(brick)wall=new(new[]{"fff0e4","eaebb8","e1d5cc","ffdbb3","e2e0db"}[k]);
            for(int i=0;i<4;i++){
                bool wide=i%2==0,gable=wide==brick,front=i==0;
                float a=wide?ex:ez;
                Face(wide?0:i==1?ex:-ex,wide?front?ez:-ez:0,i);
                float y=eave+(gable?rise*(1-a/(small?2.2275f:2.734f))-.023f:.35f);
                if(small){
                    int rows=(int)Math.Ceiling((y-.31f)/.167f);
                    float h=(y-.31f)/rows;
                    for(int row=0;row<rows;row++){
                        float baseY=.31f+row*h;
                        var timber=Tone(wall,.892f+.085f*MathF.Sin(row*2.813f+i));
                        Panel(coat,timber,Z,new(-a,baseY,.027f),new(a,baseY,.027f),
                            new(a,baseY+h,0),new(-a,baseY+h,0),.97f);
                        Panel(coat,Tone(timber,.46f),-Y,new(-a,baseY,0),new(a,baseY,0),
                            new(a,baseY,.027f),new(-a,baseY,.027f));
                    }
                }else Panel(coat,wall,Z,new(-a,.31f,0),new(a,.31f,0),new(a,y,0),new(-a,y,0),.82f);
                if(gable){
                    Panel(coat,wall,Z,new(-a,y,0),new(a,y,0),new(0,eave+rise-.02f,0));
                    if(brick){
                        foreach(int j in new[]{-1,1})Glazing(j*.635f,eave-.27f,.765f,1.226f,2);
                        Box(0,2.88f,.032f,2*a+.047f,.128f,.131f,new("ded6c9"),Coat.Mineral);
                        for(int j=0;j<7;j++)Box((j-3)*.209f,5.08f,.021f,.139f,.175f,.09f,Tone(clay,1.34f),Coat.Lime);
                    }else{
                        Glazing(0,eave+.09f,inn?1.06f:.817f,inn?1.18f:.881f,2);
                    }
                }
                if(inn){
                    Box(0,2.977f,.06f,2*a+.08f,.116f,.205f,Tone(wall,.89f),Coat.Lime);
                    foreach(float m in new[]{-1f,1f}){
                        float x=a*.555f*m;
                        Glazing(x,3.54f,1.025f,1.337f,2);
                        Reveal(x,3.54f,1.025f,1.337f,accent,front);
                        Glazing(x,.622f,wide?1.94f:1.384f,1.697f,3);
                        if(front){
                            Reveal(x,.622f,1.94f,1.697f,accent,false);
                            Balcony(x,flowers);
                            Awning(x,accent);
                            Box(x,.563f,.219f,1.922f,.215f,.376f,graphite,Coat.Iron);
                            Garland(x,.732f,.388f,1.91f,.414f,flowers);
                        }
                    }
                    if(front){
                        InnSign(0);
                        Box(0,2.734f,.074f,4.827f,.404f,.096f,accent,Coat.Iron);
                    }
                }else{
                    float at=a*.606f;
                    if(front){
                        foreach(float m in new[]{-1f,1f}){
                            float x=at*m;
                            if(small){
                                Glazing(x,.924f,1.085f,1.262f,2);
                                Box(x,1.845f,.14f,1.089f,.036f,.056f,chalk,Coat.Joinery);
                                Box(x,1.559f,.14f,.041f,1.292f,.051f,chalk,Coat.Joinery);
                                foreach(int side in new[]{-1,1})
                                    Box(x+.579f*side,1.553f,.082f,.094f,1.337f,.139f,chalk,Coat.Joinery);
                                foreach(int j in new[]{-1,1}){
                                    Box(x+.791f*j,1.562f,.048f,.31f,1.335f,.079f,accent);
                                    for(int slat=0;slat<13;slat++)Box(x+.791f*j,1.022f+slat*.09f,.087f,.264f,.06f,.045f,Vary(accent));
                                }
                            }else if(brick){
                                Glazing(x,.946f,.984f,1.241f,2);
                                Box(x,1.813f,.137f,.974f,.036f,.054f,concrete,Coat.Iron);
                            }else Glazing(x,.692f,1.327f,1.493f,3);
                            if(brick)Reveal(x,.946f,.984f,1.241f,accent,true);
                            else if(!small)Reveal(x,.692f,1.327f,1.493f,accent,false);
                            if(small||brick){
                                Box(x,.821f,.215f,1.149f,.161f,.28f,accent,Coat.Iron);
                                Garland(x,.931f,.333f,1.095f,.314f,flowers);
                            }
                        }
                    }else if(!wide&&small){
                        Glazing(0,.911f,1.062f,1.285f,2);
                        foreach(int side in new[]{-1,1}){
                            Box(side*.847f,1.55f,.054f,.49f,1.363f,.08f,accent);
                            for(int l=0;l<14;l++)Box(side*.847f,.971f+l*.088f,.101f,.408f,.062f,.034f,Vary(accent));
                        }
                    }else if(i==2){
                        Glazing(-.302f*a,.812f,1.741f,1.406f,2);
                        Glazing(.59f*a,1.371f,.679f,.821f,1);
                        if(!small)CottageBench(0,1);
                    }else{
                        Glazing(-a*.404f,brick?1.107f:.866f,1.221f,brick?1.192f:1.427f,2);
                        Glazing(a*.437f,.866f,.782f,1.427f,1);
                        if(solar||brick)Box(0,2.618f,.034f,2*a,.105f,.122f,brick?new("e6d7bd"):concrete,Coat.Mineral);
                    }
                }
                if(brick&&i==1)Bicycle();
                if(inn&&i==3)Trellis(0,4.611f,.134f);
                if(front){
                    if(small||inn)Mouldings(2*a,eave,accent,small);
                    Entry(small?new("634737"):accent,inn,small);
                    if(small||inn||brick){
                        Climber(a-.234f,inn?4.94f:eave-.13f,-1,small?new("fff2e4"):flowers);
                        if(inn)Climber(-a+.24f,4.01f,1,new("d77b89"));
                    }
                    if(!inn)GardenPot(-a+.434f,.41f,flowers);
                }
            }
            Face(0,0,brick?1:0);
            float roofW=brick?5.61f:inn?InnSpan:HutSpan,roofD=small?4.455f:5.468f;
            Roof(roofW,roofD,eave,rise,clay,patina:small||brick,slate:small);
            if(solar)Collector(eave,rise,roofD/2);
            if(inn){
                foreach(int side in new[]{-1,1})Dormer(1.957f*side,eave,1.944f,wall,accent);
            }
            if(small){
                Face(0,0,2);
                RoofLight(-.739f,eave,rise,roofD/2);
                Face();
            }
            if(!solar)Chimney(inn?-2.617f:1.408f,-.777f,eave+rise-1.026f);
            Face();
        }

        void Entry(Color colour,bool cafe,bool small){
            Box(0,.077f,.317f,1.429f,.154f,.629f,new("a2a19a"),Coat.Mineral);
            Box(0,.159f,.293f,1.41f,.033f,.601f,concrete,Coat.Mineral);
            Box(0,1.248f,.054f,1.172f,2.203f,.133f,graphite,Coat.Iron);
            Box(0,1.208f,.133f,1.005f,2.081f,.05f,colour,Coat.Timber);
            DoorTrim(colour,cafe);
            Glazing(-.161f,cafe?.482f:.937f,cafe?.553f:.389f,cafe?1.604f:1.177f,1,.136f);
            Turn(new(.36f,.966f,.203f),new(.36f,1.407f,.203f),.021f,.021f,aluminium);
            foreach(float y in new[]{.975f,1.398f})
                Turn(new(.36f,y,.156f),new(.36f,y,.221f),.025f,.025f,aluminium);
            Box(.779f,1.157f,.073f,.297f,.356f,.135f,graphite,Coat.Iron);
            Box(.779f,1.245f,.151f,.243f,.043f,.027f,aluminium,Coat.Iron);
            Box(.779f,1.166f,.145f,.119f,.037f,.021f,concrete,Coat.Iron);
            if(!cafe){
                // Laminated canopy with steel ties. No extension into the navigable path.
                Box(0,2.403f,.335f,1.689f,.066f,.684f,graphite,Coat.Iron);
                Box(0,2.439f,.335f,1.593f,.027f,.616f,aluminium,Coat.Iron);
                foreach(int k in new[]{-1,1}){
                    Beam(new(.696f*k,2.426f,.624f),new(.696f*k,small?2.732f:2.864f,0),.023f,.023f,zinc,Coat.Iron);
                }
            }
            Box(-.779f,1.78f,.036f,.27f,.239f,.064f,new("244865"),Coat.Iron);
        }
        // Flush roof panels are an architectural detail of a neighbour's home.
        void Collector(float h,float rise,float edge){
            var slope=new Vector3(0,rise,-edge).Normalized();
            var n=new Vector3(0,edge,rise).Normalized();
            for(int col=0;col<4;col++){
                var p=new Vector3((col-1.5f)*1.074f,h,edge)+slope*1.569f+n*.164f;
                Prism(p,X*.526f,slope*.965f,n*.043f,aluminium,Coat.Iron);
                Prism(p+n*.046f,X*.508f,slope*.944f,n*.009f,new("1e3249"),Coat.Iron);
                for(int row=0;row<10;row++)
                    for(int j=0;j<5;j++){
                        var m=p+n*.056f+X*((j-2)*.198f)+slope*((row-4.5f)*.184f);
                        Panel(Coat.Iron,Vary(new Color("2a4259")),n,m-X*.096f-slope*.089f,m+X*.096f-slope*.089f,
                            m+X*.096f+slope*.089f,m-X*.096f+slope*.089f);
                    }
            }
        }
    }
}

public static partial class Architecture
{
    sealed partial class Builder
    {
        void RoofLight(float x,float h,float rise,float edge){
            var slope=new Vector3(0,rise,-edge).Normalized();
            var n=new Vector3(0,edge,rise).Normalized();
            var p=new Vector3(x,h,edge)+slope*1.41f+n*.121f;
            Prism(p,X*.541f,slope*.648f,n*.083f,graphite,Coat.Iron);
            Prism(p+n*.086f,X*.466f,slope*.562f,n*.021f,new("446273"),Coat.Pane);
        }
        // A parked town bike against the brick gable, entirely within the property.
        // Never advertised as transport or added to the player's inventory.
        void Bicycle(){
            var tyre=new Color("242526");
            var teal=new Color("418890");
            Vector3 p=new(-.46f,.344f,.224f),q=p+X*1.142f;
            foreach(var centre in new[]{p,q}){
                for(int i=0;i<24;i++){
                    Vector3 On(int index,float r)=>centre+(X*Mathf.Cos(index*Mathf.Tau/24)+Y*Mathf.Sin(index*Mathf.Tau/24))*r;
                    Beam(On(i,.325f),On(i+1,.325f),.046f,.044f,tyre,Coat.Iron);
                    Beam(On(i,.295f),On(i+1,.295f),.017f,.018f,aluminium,Coat.Iron);
                    if(i%2==0)Beam(centre,On(i,.292f),.006f,.006f,aluminium,Coat.Iron);
                    if(i<=12)Beam(On(i,.37f),On(i+1,.37f),.021f,.076f,graphite,Coat.Iron);
                }
            }
            var crank=p+new Vector3(.441f,-.062f,.033f);
            var saddle=p+new Vector3(.291f,.621f,.024f);
            var head=q+new Vector3(-.119f,.551f,.031f);
            void Tube(Vector3 a,Vector3 b)=>Beam(a,b,.043f,.044f,teal,Coat.Iron);
            Tube(p,crank);Tube(crank,saddle);Tube(p,saddle-Y*.166f);
            Tube(saddle-Y*.182f,head-Y*.094f);Tube(crank,head-Y*.172f);Tube(q,head);
            Turn(crank,crank+Z*.057f,.095f,.095f,graphite);
            Beam(crank+Z*.057f,p+Z*.081f,.031f,.013f,iron,Coat.Iron);
            Box(saddle.X,saddle.Y,.222f,.246f,.071f,.143f,tyre,Coat.Iron);
            var bar=head+X*.063f+Y*.165f;
            Beam(head,bar,.032f,.037f,aluminium,Coat.Iron);
            Beam(bar-Z*.212f,bar+Z*.212f,.026f,.027f,aluminium,Coat.Iron);
            foreach(int i in new[]{-1,1}){
                var tip=bar+Z*(.211f*i);Beam(tip,tip-X*.139f,.037f,.034f,tyre,Coat.Iron);
            }
            Box(-.474f,.776f,.211f,.473f,.035f,.156f,iron,Coat.Iron);
            Box(-.644f,.575f,.329f,.272f,.349f,.169f,new("af6e39"),Coat.Timber);
            Box(-.644f,.646f,.408f,.278f,.107f,.045f,new("794a2c"),Coat.Timber);
        }
        // Three planting patterns, four seasons, twelve shared meshes in the entire scene.
        public void Border(int variation){
            int season=variation/3,group=variation%3;
            var limestone=group==1?new Color("878175"):new Color("aaa292");
            Box(0,.098f,0,.957f,.222f,.951f,Tone(limestone,.73f),Coat.Mineral);
            Box(0,.204f,0,.981f,.089f,.982f,limestone,Coat.Mineral);
            Box(0,.249f,0,.844f,.019f,.847f,new("503721"),Coat.Mineral);
            var leaf=new Color(new[]{"61903e","587a31","867431","656543"}[season]);
            var flowers=new Color(new[]{"bd75a8","fff1cd","c55957"}[(group+season)%3]);
            for(int i=0;i<18;i++){
                float angle=i*2.39996f;
                var dir=X*Mathf.Cos(angle)+Z*Mathf.Sin(angle);
                var p=Y*.249f+dir*(.354f*Mathf.Sqrt(i/18f));
                float h=Rand(.23f,.546f)*(season==3?.56f:1);
                for(int j=0;j<7;j++){
                    var to=X*Mathf.Cos(j+angle)+Z*Mathf.Sin(j+angle);
                    var end=p+to*Rand(.066f,.144f)+Y*h*Rand(.47f,1.013f);
                    Leaf(p,end,.047f,Vary(leaf,.245f));
                }
                if(season!=3&&i%2==0){
                    var top=p+Y*(h+.034f);
                    Beam(p,top,.009f,.009f,leaf);
                    Round(top,group==0?.045f:.069f,group==0?.122f:.054f,Vary(flowers,.138f));
                }
            }
        }
    }
}
