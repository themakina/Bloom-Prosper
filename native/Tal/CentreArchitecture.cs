using Godot;
using Bloom;
namespace Tal;

public static partial class Architecture
{
    internal static Node3D Tub(Site b,int season){
        var m=new Builder();m.GardenStock(b.Display!,season);
        var model=new MeshInstance3D{Mesh=m.Finish(),Name="Kübel"};
        bases.Add(model,m.Sole());
        return model;
    }
    sealed partial class Builder
    {
        public void GardenStock(string key,int season){
            bool apple=Valley.Library.Varieties.ContainsKey(key);
            var p=apple?null:Valley.Pots[key];
            float height=(p?.Height??98)*.01f;
            float radius=height<.45f?.128f:height<.85f?.146f:.176f;
            float rim=Math.Min(radius*1.41f,height*.41f);
            string form=p?.Form??"Baum";
            Color paint=form switch{"Baum" or "Nadel"=>graphite,"Fächer"=>silver,"Strauch"=>fir,_=>new("b56746")};
            if(form is "Baum" or "Nadel" or "Fächer" or "Strauch")Crock(Vector3.Zero,radius,rim,paint,18);
            else Pottery(radius,rim);
            float span=height-rim;
            var root=Y*(rim*.91f);
            bool tree=form is "Baum" or "Nadel";
            bool conifer=form=="Nadel",leafy=form=="Fächer";
            Color green=conifer?new("356150"):season switch{2 when tree=>new("ae6c32"),3=>new("72826a"),0=>new("8aad53"),_=>new("52824a")};
            if(tree)Turn(root,Y*(height-.06f),.021f,.007f,oak,Coat.Timber,6);
            int count=tree?14:form=="Strauch"?10:8;
            var flower=new Color(p?.Blossom??"fff3ed");
            for(int i=0;i<count;i++){
                float angle=i*2.39996f+height*7;
                var dir=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));
                float a=i/(float)count;
                var start=tree?root+Y*span*(.34f+.58f*a):root;
                float spread=Math.Min(.205f,span*.58f);
                var tip=tree?start+dir*(spread*(conifer?.96f-a*.77f:.55f+.4f*Mathf.Sin(a*3.14f)))+Y*.05f:
                    root+Y*(span*Rand(.52f,1))+dir*spread*Rand(.42f,1);
                Beam(start,tip,.01f,.009f,tree?oak:green,tree?Coat.Timber:Coat.Linen);
                if(tree&&!conifer&&season==3)continue;
                for(int j=0;j<4;j++){
                    var bud=start.Lerp(tip,.3f+.21f*j);
                    var spreader=(dir*.4f+dir.Cross(Y)*(j%2==0?1:-1)).Normalized();
                    var end=bud+spreader*(leafy?.118f:.057f)+Y*(conifer?-.044f:.04f);
                    Lamina(bud,end,Y+dir*.41f,conifer?.019f:leafy?.048f:.031f,Vary(green,.19f),false);
                }
                if(season!=3&&p!=null&&p.Blossom!="89a754"&&i%2==0){
                    Coneflower(tip,(Y+dir*.82f).Normalized(),.048f,flower,6,angle);
                }
            }
        }
    }
    // One static shell, an independent cutaway and a single batched aisle structure.
    internal static ArrayMesh CentreMesh(string part,MarketHall hall){
        var id=(part,hall.LimitZ);
        if(installations.TryGetValue(id,out var shared))return shared;
        var b=new Builder();
        switch(part){
            case "base":b.FloorAndParking(hall);break;
            case "roof":b.SalesRoof();b.NurseryRoof(hall);break;
            case "lamps":b.Diffusers();break;
            case "door":b.Slider();break;
            case "bay":b.Racks(hall);break;
            case "gate":b.LoadingGate();break;
            default:throw new ArgumentException(part);
        }
        return installations[id]=b.Finish();
    }
    internal static ArrayMesh Trolley(CartSize size){
        if(carts.TryGetValue(size,out var mesh))return mesh;
        var b=new Builder();b.TrolleyFrame(size);return carts[size]=b.Finish();
    }
    internal static ArrayMesh DisplayProduct(DisplayBay bay){
        if(assortment.TryGetValue(bay.Product,out var mesh))return mesh;
        if(bay.Product=="werk.spaten")return assortment[bay.Product]=Haven.Model(Haven.Prop.Spade).Parts.Single().Mesh;
        var b=new Builder();b.StockModel(bay);
        var product=Valley.RangeGoods[bay.Product];
        var model=b.Finish();
        if(product.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen)
            PrintPacket(model,Valley.SeedOf(product.Key));
        return assortment[bay.Product]=model;
    }
    internal static Node3D SiteWork(Site site,ConstructionQuote plan){
        var b=new Builder();b.Project(site,plan);
        var node=new MeshInstance3D{Mesh=b.Finish(),Name="Bauplatz"};
        Sign(node,$"{plan.Name}   {plan.Step}/{plan.Total}",new(0,.728f,(float)site.Depth*.5f+.031f),.131f,Colors.White);
        return node;
    }
    sealed partial class Builder
    {
        static readonly Color fir=new("14534b"),saffron=new("e8a236"),paper=new("f5f0d7"),silver=new("bdd0cb");
        public void FloorAndParking(MarketHall hall){
            Box(52.5f,-.062f,(hall.LimitZ-12)*.5f,17.92f,.149f,-hall.LimitZ-11.8f,new("acada1"),Coat.HallFloor);
            for(int i=0;i<=hall.OutsideRows;i++){
                float z=-12.5f-i*3;
                for(int j=-1;j<=1;j+=2){
                    Box(52.5f+j*8.9f,.61f,z,.107f,1.21f,.1f,graphite,Coat.Iron);
                    Box(52.5f+j*8.9f,.94f,z-1.42f,.04f,.071f,2.95f,silver,Coat.Iron);
                }
            }
            Box(52.5f,.346f,hall.LimitZ+.04f,17.88f,.692f,.13f,fir,Coat.Iron);
            Box(50,-.08f,0,28,.164f,28,new("666f72"),Coat.Asphalt);
            Box(52.5f,-.044f,0,18.89f,.11f,24.5f,new("b4aea1"),Coat.HallFloor);
            for(int i=0;i<5;i++){
                float z=-11.6f+i*2.52f;
                Box(39,.012f,z,4.76f,.012f,.081f,paper,Coat.Iron);
                if(i!=4)Box(37,.091f,z+1.24f,.2f,.17f,1.64f,concrete,Coat.Mineral);
            }
            for(int i=0;i<8;i++){
                Box(40+i*.33f,.012f,2,.17f,.011f,2.1f,paper,Coat.Mineral);
                Box(41.8f,.014f,6.83f+i*.65f,.7f,.016f,.105f,saffron,Coat.Iron);
            }
            Box(39,.011f,.34f,6,.012f,.065f,silver,Coat.Iron);
            Box(39,.011f,3.55f,6,.012f,.065f,silver,Coat.Iron);
            for(int i=0;i<16;i++)Box(44+i,.017f,-1,.012f,.01f,21,concrete,Coat.Mineral);
            for(int i=0;i<18;i++)Box(52,.017f,-11+i,16,.01f,.012f,concrete,Coat.Mineral);
            // Slatted sill, glass shopfront, stockroom recess and dispatch ledge.
            Box(47.74f,.19f,-11.5f,8.48f,.38f,.19f,concrete,Coat.Mineral);
            Box(57.76f,.19f,-11.5f,7.48f,.38f,.19f,concrete,Coat.Mineral);
            Box(61.5f,.19f,0,.19f,.38f,23,concrete,Coat.Mineral);
            Box(52.5f,.19f,11.5f,18,.38f,.19f,concrete,Coat.Mineral);
            Box(43.51f,.18f,-5.24f,.2f,.36f,12.41f,fir,Coat.Iron);
            Box(43.51f,.18f,5.51f,.2f,.36f,5,fir,Coat.Iron);
            Box(43.51f,.18f,11.1f,.2f,.36f,1.1f,fir,Coat.Iron);
            Box(52.41f,.59f,7.44f,17.8f,1.18f,.15f,fir,Coat.Iron);
            Box(43.52f,.425f,9.43f,.93f,.85f,2.8f,graphite,Coat.Iron);
            Box(43.52f,.86f,9.43f,.97f,.073f,2.86f,oak);
            foreach(float z in new[]{.935f,3.065f}){
                Box(43.48f,1.35f,z,.18f,2.7f,.112f,fir,Coat.Iron);
                Box(43.37f,1.2f,z,.04f,.269f,.135f,saffron,Coat.Iron);
            }
            Box(43.48f,2.704f,2,.24f,.19f,2.28f,graphite,Coat.Iron);
            // Scanner, belt, payment terminal and pickup point.
            Box(45.52f,.43f,5,.82f,.86f,1.92f,fir,Coat.Iron);
            Box(45.52f,.88f,5,.9f,.082f,2,aluminium,Coat.Iron);
            Box(45.52f,.93f,5.34f,.78f,.028f,1.25f,graphite,Coat.Iron);
            Box(45.52f,.94f,4.387f,.45f,.044f,.37f,new("399889"),Coat.Glass);
            Box(45.28f,1.07f,4.6f,.054f,.32f,.058f,graphite,Coat.Iron);
            Box(45.28f,1.28f,4.6f,.1f,.29f,.42f,graphite,Coat.Iron);
            Box(45.341f,1.29f,4.6f,.03f,.23f,.362f,new("a6dbb8"),Coat.Iron);
            for(int i=0;i<5;i++)Box(46.43f,.03f,4.5f+i*.47f,.49f,.011f,.09f,saffron,Coat.Iron);
            // Covered pickup lane and the warehouse's stock racks.
            for(int i=0;i<4;i++){
                float x=47+i*3.93f;
                Box(x,.08f,9.47f,3.55f,.15f,1.78f,oak);
                for(int n=-1;n<=1;n+=2)Box(x+n*1.72f,.81f,9.46f,.075f,1.62f,1.8f,graphite,Coat.Iron);
                Box(x,1.27f,9.45f,3.54f,.086f,1.78f,saffron,Coat.Iron);
            }
        }
        public void Diffusers(){
            foreach(float x in new[]{46f,51f,56f,60f})
                foreach(float z in new[]{-6f,-1.1f,3.8f})
                    Box(x,4.088f,z,.226f,.028f,2.38f,paper,Coat.Iron);
        }
        public void SalesRoof(){
            // Exposed steel rafters and suspended strip lights over the sales floor.
            foreach(float z in new[]{-6f,-1.1f,3.8f}){
                Box(52.5f,4.34f,z,18,.112f,.118f,graphite,Coat.Iron);
                Box(52.5f,4.278f,z,18,.02f,.21f,silver,Coat.Iron);
                foreach(float x in new[]{46f,51f,56f,60f}){
                    Box(x,4.197f,z,.076f,.177f,.112f,silver,Coat.Iron);
                    Box(x,4.136f,z,.275f,.078f,2.42f,graphite,Coat.Iron);
                }
            }
            Box(52.5f,4.54f,1,18.85f,.28f,21.95f,graphite,Coat.Iron);
            Box(52.5f,4.46f,-9.6f,18.94f,.113f,4.25f,new("b8dfdc"),Coat.Glass);
            for(int i=0;i<10;i++){
                float x=43.5f+i*2;
                Box(x,4.55f,-9.6f,.083f,.144f,4.31f,silver,Coat.Iron);
                if(x<52||x>54)Box(x,2.33f,-11.5f,.093f,4.41f,.14f,graphite,Coat.Iron);
                Box(x,2.33f,11.5f,.093f,4.41f,.14f,graphite,Coat.Iron);
            }
            Box(47.74f,2.37f,-11.5f,8.48f,4.06f,.112f,new("b0d7d1"),Coat.Glass);
            Box(57.76f,2.37f,-11.5f,7.48f,4.06f,.112f,new("b0d7d1"),Coat.Glass);
            Box(53,3.54f,-11.5f,2,1.72f,.113f,fir,Coat.Iron);
            Box(52.5f,2.37f,11.5f,18,4.06f,.112f,new("c0cabf"),Coat.Iron);
            Box(61.5f,2.37f,0,.14f,4.06f,23,new("d7d4be"),Coat.Lime);
            Box(52.5f,2.86f,7.44f,17.8f,3.4f,.153f,fir,Coat.Iron);
            for(int i=-11;i<12;i++){
                if(i is 1 or 2 or 8 or 9 or 10)continue;
                Box(43.5f,2.23f,i+.5f,.068f,3.78f,.982f,new("9dc6cb"),Coat.Glass);
                Box(43.5f,2.23f,i,.11f,3.8f,.066f,graphite,Coat.Iron);
            }
            Box(43.45f,4.11f,0,.36f,1.36f,23.5f,fir,Coat.Iron);
            Box(43.24f,3.51f,0,.096f,.086f,23.5f,saffron,Coat.Iron);
            Box(42.85f,3.28f,2,2,.153f,4.74f,graphite,Coat.Iron);
            Box(42.72f,3.3f,9.32f,2.43f,.18f,4.32f,graphite,Coat.Iron);
            for(int i=0;i<42;i++)Box(43.34f,2.23f,-11.32f+i*.167f,.138f,3.8f,.062f,Vary(oak));
            for(int i=0;i<6;i++)for(int j=0;j<3;j++){
                float x=46+i*2.53f,z=1+j*2.11f;
                Box(x,4.74f,z,2.44f,.083f,1.989f,new("254459"),Coat.Iron);
                for(int k=-1;k<=1;k++)Box(x+k*.59f,4.79f,z,.02f,.017f,1.987f,aluminium,Coat.Iron);
            }
        }
        public void Slider(){
            Box(0,1.3f,0,.045f,2.6f,.984f,new("c2dfe5"),Coat.Glass);
            for(int i=-1;i<=1;i+=2)Box(0,1.3f,i*.484f,.065f,2.6f,.037f,graphite,Coat.Iron);
            Box(0,1.09f,0,.056f,.083f,.97f,paper,Coat.Iron);
        }
        public void LoadingGate(){
            Box(0,1.18f,0,.07f,2.36f,2.93f,graphite,Coat.Iron);
            for(int i=0;i<17;i++)Box(-.05f,.077f+i*.134f,0,.048f,.118f,2.914f,silver,Coat.Iron);
        }
        public void Racks(MarketHall hall){
            foreach(var d in hall.Bays){
                var p=hall.Local(d.Shelf);
                float x=p.X+.5f,z=p.Z+.5f;
                if(Valley.Potted(d.Product)||Valley.Library.Varieties.ContainsKey(d.Product)){
                    // Open slats drain onto the gravel. Two feet support each bench.
                    for(int k=-2;k<=2;k++)Box(x,.164f,z+k*.153f,.983f,.042f,.139f,Vary(oak));
                    foreach(int side in new[]{-1,1}){
                        Box(x+side*.374f,.082f,z,.091f,.139f,.76f,iron,Coat.Iron);
                        Box(x+side*.374f,.029f,z,.154f,.023f,.8f,graphite,Coat.Iron);
                    }
                    Box(x,.133f,z+.398f,.99f,.072f,.016f,fir,Coat.Iron);
                    Box(x,1.45f,z-.35f,.036f,.9f,.039f,graphite,Coat.Iron);
                    Box(x,.667f,z-.35f,.036f,.98f,.039f,graphite,Coat.Iron);
                    Box(x,1.546f,z-.35f,.979f,.243f,.048f,fir,Coat.Iron);continue;
                }
                Box(x,.68f,z-.38f,.991f,1.36f,.044f,fir,Coat.Iron);
                for(int k=-2;k<=2;k++)Box(x+k*.171f,.68f,z-.352f,.018f,1.36f,.016f,iron,Coat.Iron);
                for(int j=-1;j<=1;j+=2)Box(x+j*.475f,.72f,z,.047f,1.44f,.784f,graphite,Coat.Iron);
                for(int i=0;i<3;i++){
                    if(d.Product=="werk.spaten"&&i>0)break;
                    Box(x,.155f+.445f*i,z,.956f,.055f,.77f,oak);
                    Box(x,.163f+.445f*i,z+.392f,.99f,.087f,.038f,i==0?saffron:silver,Coat.Iron);
                    Box(x,.163f+.445f*i,z+.414f,.235f,.071f,.009f,paper,Coat.Linen);
                    Box(x-.086f,.163f+.445f*i,z+.42f,.036f,.051f,.004f,fir,Coat.Linen);
                    Box(x+.022f,.173f+.445f*i,z+.42f,.125f,.011f,.004f,graphite,Coat.Linen);
                    Box(x+.003f,.153f+.445f*i,z+.42f,.087f,.006f,.004f,graphite,Coat.Linen);
                    // Thin shelf lip keeps the standing packs on the deck.
                    Box(x,.217f+.445f*i,z+.345f,.916f,.009f,.019f,aluminium,Coat.Iron);
                }
                if(d.Product=="werk.spaten"){
                    // Floor socket and two clips grip the shaft below the D-handle.
                    Box(x,.194f,z-.243f,.311f,.023f,.115f,graphite,Coat.Iron);
                    foreach(int side in new[]{-1,1})
                        Box(x+side*.031f,1.033f,z-.281f,.016f,.038f,.192f,brass,Coat.Iron);
                }
                // Clip-on channel at eye level, vertical steel uprights and
                // anti-lift pins. Readable from the same aisle as the stock.
                Box(x,1.527f,z+.365f,.986f,.226f,.053f,fir,Coat.Iron);
                Box(x,1.652f,z+.369f,.995f,.021f,.078f,oak,Coat.Joinery);
                Box(x,1.419f,z+.399f,.974f,.023f,.019f,saffron,Coat.Iron);
                for(int j=-1;j<=1;j+=2){
                    Box(x+j*.456f,.07f,z+.317f,.074f,.112f,.118f,iron,Coat.Iron);
                    Box(x+j*.458f,1.504f,z+.352f,.029f,.264f,.047f,graphite,Coat.Iron);
                    for(int i=0;i<3;i++)
                        Turn(new(x+j*.456f,.163f+i*.445f,z+.407f),new(x+j*.456f,.163f+i*.445f,z+.421f),.016f,.014f,brass,Coat.Iron,6);
                }
            }
        }
        public void TrolleyFrame(CartSize size){
            bool hand=size==CartSize.Handkorb;
            float y=hand?0:.18f,w=hand?.388f:.549f,d=hand?.28f:size==CartSize.Einkaufswagen?.64f:.825f;
            Box(0,y+.024f,0,w,.049f,d,hand?fir:graphite,Coat.Iron);
            for(int j=-1;j<=1;j+=2){
                if(!hand)for(int k=-1;k<=1;k+=2){
                    Box(j*w*.409f,.163f,k*d*.36f,.038f,.079f,.049f,aluminium,Coat.Iron);
                    Box(j*w*.389f,.133f,k*d*.36f,.018f,.106f,.035f,graphite,Coat.Iron);
                }
                if(size!=CartSize.Plattformwagen){
                    float h=hand?.219f:.363f;
                    for(int k=-1;k<=1;k+=2)
                        Beam(new(j*w*.448f,y+.04f,k*d*.442f),new(j*w*.511f,y+h,k*d*.513f),.022f,.022f,silver,Coat.Iron);
                    for(int k=1;k<=5;k++){
                        float p=k*.2f,a=.44f+p*.071f;
                        float band=k==5?.032f:hand?.029f:.009f;
                        var tint=hand||k==5?fir:aluminium;
                        Box(j*w*a,y+.034f+p*(h-.034f),0,.011f,band,d*a*2,tint,Coat.Iron);
                        Box(0,y+.034f+p*(h-.034f),j*d*a,w*a*2,band,.011f,tint,Coat.Iron);
                    }
                    for(int k=-3;k<=3;k++){
                        Beam(new(j*w*.44f,y+.043f,k*d*.119f),new(j*w*.51f,y+h,k*d*.121f),.008f,.009f,silver,Coat.Iron);
                        Beam(new(k*w*.12f,y+.043f,j*d*.44f),new(k*w*.121f,y+h,j*d*.51f),.009f,.008f,silver,Coat.Iron);
                    }
                }
                float reach=hand?0:-d*.46f;
                Beam(new(j*w*.43f,y+.035f,reach),new(j*w*.43f,hand?.444f:.862f,reach-.085f),.03f,.031f,aluminium,Coat.Iron);
            }
            Box(0,hand?.442f:.867f,(hand?0:-d*.46f)-.085f,w,.043f,.043f,saffron,Coat.Iron);
        }
        public void StockModel(DisplayBay bay){
            var p=Valley.RangeGoods[bay.Product];
            if(p.Kind==SupplyKind.Obstbäume||Valley.Potted(p.Key)){GardenStock(p.Key,1);return;}
            if(p.Kind==SupplyKind.Werkzeuge){
                Box(0,.162f,0,.209f,.32f,.048f,graphite,Coat.Iron);
                if(p.Key=="werk.schnur"){
                    Turn(new(0,.135f,.04f),new(0,.135f,.179f),.084f,.087f,oak,Coat.Linen);
                }else if(p.Key=="werk.ernte"){
                    for(int j=-1;j<=1;j+=2){
                        Beam(new(.067f*j,.03f,.061f),new(-.052f*j,.299f,.061f),.027f,.026f,aluminium,Coat.Iron);
                        Box(.053f*j,.052f,.082f,.048f,.072f,.033f,saffron,Coat.Iron);
                    }
                }else{
                    Box(0,.134f,.053f,.031f,.251f,.035f,oak);
                    Box(0,.245f,.059f,p.Key=="werk.ratsche"?.057f:.155f,.091f,.035f,aluminium,Coat.Iron);
                    Box(0,.051f,.053f,.061f,.081f,.041f,saffron,Coat.Iron);
                }
                return;
            }
            if(p.Kind==SupplyKind.Küche){Jar(p.Key);return;}
            if(p.Kind is SupplyKind.Saatgut or SupplyKind.Großpackungen){Packet(p);return;}
            if(Technical(p.Key))return;
            if(p.Key=="stoff.holz"){
                for(int i=0;i<4;i++)Box(0,i*.049f+.031f,0,.202f,.046f,.286f,Vary(oak));
                Box(0,.11f,0,.216f,.212f,.032f,fir,Coat.Linen);return;
            }
            if(p.Key=="stoff.stein"){
                for(int i=0;i<2;i++)Box(0,.053f+i*.105f,0,.203f,.1f,.278f,Vary(concrete),Coat.Mineral);return;
            }
            if(p.Key=="netz.ventil"){
                Turn(new(0,.092f,-.128f),new(0,.092f,.128f),.065f,.065f,brass);
                Turn(new(0,.101f,0),new(0,.205f,0),.032f,.032f,graphite);
                Box(0,.22f,0,.169f,.039f,.06f,new("c0503d"),Coat.Iron);return;
            }
            if(p.Kind is SupplyKind.Garten or SupplyKind.Tierbedarf){Sack(p);return;}
            Box(0,.114f,0,.198f,.217f,.275f,p.Key=="stoff.stahl"?graphite:oak,Coat.Iron);
            Box(0,.114f,0,.042f,.227f,.284f,saffron,Coat.Linen);
            Box(0,.161f,.145f,.158f,.067f,.01f,paper,Coat.Linen);
        }
        public void Project(Site b,ConstructionQuote q){
            float w=b.Width*.5f,d=b.Depth*.5f;
            for(int j=-1;j<=1;j+=2){
                for(int k=-1;k<=1;k+=2){
                    Box(j*(w-.12f),.381f,k*(d-.12f),.07f,.77f,.07f,oak);
                    Box(j*(w-.12f),.72f,k*(d-.12f),.089f,.089f,.089f,saffron);
                }
                Box(j*(w-.12f),.113f,0,.022f,.023f,d*2-.25f,saffron);
                Box(0,.113f,j*(d-.12f),w*2-.25f,.023f,.022f,saffron);
            }
            Box(0,.723f,d-.014f,1.65f,.276f,.059f,fir,Coat.Iron);
            for(int n=0;n<Math.Min(q.Step,b.Modules);n++){
                var module=b.Spec.Width;
                float x=(n%b.Bays-(b.Bays-1)*.5f)*module,z=(n/b.Bays-(b.Rows-1)*.5f)*b.Spec.Depth;
                Box(x,.065f,z,module-.13f,.128f,b.Spec.Depth-.13f,concrete,Coat.Mineral);
                if(q.Step<=b.Modules+n)continue;
                for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
                    Box(x+i*(module*.5f-.16f),1.25f,z+j*(b.Spec.Depth*.5f-.16f),.117f,2.5f,.117f,oak);
                for(int i=-1;i<=1;i+=2)Box(x,2.45f,z+i*(b.Spec.Depth*.5f-.16f),module-.2f,.148f,.145f,oak);
                if(q.Step>2*b.Modules+n)Box(x,2.58f,z,module-.06f,.117f,b.Spec.Depth-.06f,graphite,Coat.Iron);
            }
            Deliveries(q,w,d);
        }
    }
}
