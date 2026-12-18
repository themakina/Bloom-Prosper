using Godot;
namespace Tal;

public static partial class Architecture
{
    static ArrayMesh? slider,indicator;

    // Hinges are local to the ridge. The two equal-length levers fold in
    // the plane between the sash and the purlin, even on a rotated house.
    internal const float Bay=GlassWidth/8;
    static readonly Vector3 Pivot=new(-2*Bay,GlassEave+GlassRise+.033f,0);
    static readonly Vector3 Lip=new(0,-GlassRise*.5f,GlassDepth*.25f);
    static ArrayMesh? sash,link;
    internal sealed class RoofVent
    {
        const float Length=.393f;
        readonly MeshInstance3D window,lower,upper;
        readonly Site site;
        ClimateGrid? climate;
        int minute=-1;
        float heat;
        public float Angle {get;private set;}
        internal Vector3 Base=>Pivot+Lip+new Vector3(.364f,-.076f,0);
        internal Vector3 Tip=>window.Transform*(Lip+new Vector3(.364f,-.021f,0));
        internal Vector3 Elbow=>lower.Transform*(Vector3.Up*Length);
        internal Vector3 End=>upper.Transform*(Vector3.Up*Length);
        public RoofVent(Node3D model,Site glass,Valley v){
            site=glass;
            if(sash==null){
                var leaf=new Builder();
                leaf.RoofWindow();
                sash=leaf.Finish();
                var arm=new Builder();
                arm.Scissor(Length);
                link=arm.Finish();
            }
            window=new(){Name="Dachflügel",Mesh=sash,Position=Pivot};
            lower=new(){Name="Unterarm",Mesh=link};
            upper=new(){Name="Oberarm",Mesh=link};
            model.AddChild(window);model.AddChild(lower);model.AddChild(upper);
            Update(v,true);
        }
        internal static float Opening(float temperature,float daylight,string sky)=>
            sky is "rain" or "snow"?0:.59f*Mathf.SmoothStep(20,31,temperature)*Mathf.SmoothStep(.04f,.5f,daylight);

        public void Update(Valley v,bool init=false){
            int now=(int)v.F.Minutes;
            if(climate!=v.Climate){climate=v.Climate;heat=v.ClimateAt(site).Temperature;}
            else if(now==minute&&!init)return;
            minute=now;
            float sun=SunPosition.At(v.F.Season,v.F.Date,v.F.Options.Length,now/60f).Height;
            float next=Opening(heat,sun,v.F.Weather);
            if(!init&&Mathf.IsEqualApprox(next,Angle))return;
            Pose(next);
        }
        internal void Pose(float angle){
            Angle=angle;
            window.Rotation=new(-angle,0,0);
            var delta=Tip-Base;
            var fold=Base+delta*.5f-Vector3.Right*Mathf.Sqrt(Length*Length-delta.LengthSquared()*.25f);
            lower.Transform=new(new Basis(new Quaternion(Vector3.Up,(fold-Base).Normalized())),Base);
            upper.Transform=new(new Basis(new Quaternion(Vector3.Up,(Tip-fold).Normalized())),fold);
        }
    }

    static void SlidingDoor(Node3D model)
    {
        if(slider==null){
            var b=new Builder();
            b.GlassLeaf();
            slider=b.Finish();
        }
        model.AddChild(new MeshInstance3D{Name="Schiebetür",Mesh=slider,Position=new(0,0,1.942f)});
    }

    // Both trays use the same local soil and plant coordinates. Only the outdoor
    // frame extends down to the meadow, the glasshouse already has a raised floor.
    internal const float FieldLift=.26f, GlassLift=.28f, BoardTop=.118f;
    internal static float BedLift(Site site)=>site.Kind=="glass"?GlassLift:site.Raised?FieldLift:0;

    // The edging follows a continuous cultivated strip. Each bit
    // represents one metre, so staggered neighbours also leave their common
    // edge open. The greenhouse contains a separate tray on its raised floor.
    static readonly Dictionary<(int Edges,int Grain,bool Raised),ArrayMesh> edging=[];
    internal static int BedEdges(Site bed,Dictionary<Cell,Site> map)
    {
        if(bed.Kind=="glass")return 255;
        int mask=0;
        for(int side=0;side<4;side++)for(int half=0;half<2;half++){
            int dx=2*half-1,dz=3;
            for(int i=0;i<((side-bed.Dir)&3);i++)(dx,dz)=(dz,-dx);
            var outside=bed.At.Offset((dx+1)/2,(dz+1)/2);
            if(map.GetValueOrDefault(outside) is not {Kind:"bed",Form:null} other||other.Raised!=bed.Raised)mask|=1<<(side*2+half);
        }
        return mask;
    }
    internal static void EdgeBoards(Node3D bed,int mask,int variant,bool raised){
        if(mask==0)return;
        var key=(mask,variant,raised);
        if(!edging.TryGetValue(key,out var mesh)){
            var b=new Builder(317+variant*269);
            b.BedBoards(mask,raised?FieldLift:0);
            edging[key]=mesh=b.Finish();
        }
        bed.AddChild(new MeshInstance3D{Mesh=mesh,Name="Beetrand"});
    }

    sealed partial class Builder
    {
        public void BedBoards(int mask,float lift){
            for(int side=0;side<4;side++){
                int flags=(mask>>(side*2))&3;
                if(flags==0)continue;
                Face(0,0,side);
                bool cornerA=(mask&(2<<(((side+3)&3)*2)))!=0;
                bool cornerB=(mask&(1<<(((side+1)&3)*2)))!=0;
                float a=(flags&1)==0?0:cornerA?-.954f:-.999f;
                float b=(flags&2)==0?0:cornerB?.954f:.999f;
                var board=Vary(new("9f7652"),.174f);
                float mid=(a+b)*.5f,h=Rand(.111f,.12f);
                // Recessed joints, darker wood at the soil line and continuous
                // corner posts. Keep all courses in the same cached mesh.
                if(lift>0){
                    float course=lift*.5f;
                    for(int row=0;row<2;row++){
                        float seam=-.044f-row*course;
                        Box(mid,seam-course*.5f,.973f,b-a,course,.042f,Tone(board,row==0?.93f:.77f));
                        Box(mid,seam,.995f,b-a,.009f,.003f,Tone(board,.48f));
                    }
                    Box(mid,-lift+.015f,.995f,b-a,.048f,.003f,Tone(board,.51f));
                }
                Box(mid,(h-.044f)*.5f,.973f,b-a,h+.044f,.044f,board);
                Box(mid,h+.003f,.973f,b-a,.008f,.034f,Tone(board,1.18f));
                Box(mid,.021f,.996f,b-a,.042f,.002f,Tone(board,.64f));
                foreach(float x in new[]{a+.069f,b-.069f}){
                    foreach(float y in new[]{.042f,.089f}){
                        var pin=new Vector3(x,y,.994f);
                        Turn(pin,pin+Z*.0035f,.0062f,.0057f,zinc,Coat.Iron,7);
                    }
                    float peg=x<a+.12f?a+.036f:b-.036f;
                    float high=Rand(.143f,.196f);
                    if(lift>0){
                        Box(peg,(h-lift)*.5f,.983f,.058f,h+lift+.018f,.033f,Tone(board,.83f));
                        var bolt=new Vector3(peg,-.114f,.998f);
                        Turn(bolt,bolt+Z*.002f,.009f,.008f,zinc,Coat.Iron,7);
                    }
                    Box(peg,(high-.035f)*.5f,.924f,.048f,high+.035f,.055f,Tone(board,.84f),Coat.Timber);
                    Box(peg,high,.924f,.041f,.005f,.048f,Tone(board,1.08f));
                }
                if(cornerB&&(flags&2)!=0)
                    Box(.974f,.047f-lift*.5f,.974f,.042f,.19f+lift,.042f,Tone(board,.73f));
            }
            Face();
        }
    }
    static readonly Vector3 WellTube=new(-.207f,.538f,-.322f);
    static void SightGauge(Node3D model,bool well)
    {
        if(indicator==null){
            var b=new Builder();
            b.FloatLevel();
            indicator=b.Finish();
        }
        model.AddChild(new MeshInstance3D{Name="Pegel",Mesh=indicator,Position=well?WellTube:new(-.605f,.484f,.451f)});
    }

    internal static Vector3 Outlet(int sign)=>new(sign*(GlassWidth*.5f+.036f),.154f,
        sign*(GlassDepth*.5f+.064f));

    sealed partial class Builder
    {
        void GlassDrain(int side,Color frame)
        {
            // The sliding rail runs under the front channel. Brackets occupy
            // the remaining bays so that the door has a clear opening.
            const float a=GlassWidth*.5f;
            var nozzle=Outlet(side);
            var centre=new Vector3(0,GlassEave+.048f,nozzle.Z);
            var rail=centre-X*a;
            Vector3 Arc(int j)=>Z*(.045f*side*Mathf.Cos(j*Mathf.Pi/8))-Y*(.041f*Mathf.Sin(j*Mathf.Pi/8));
            for(int j=0;j<8;j++){
                var p=rail+Arc(j);
                var q=rail+Arc(j+1);
                var n=Arc(j)+Arc(j+1);
                Panel(Coat.Iron,aluminium,n,p,q,q+X*GlassWidth,p+X*GlassWidth);
                var lip=n.Normalized()*.0025f;
                Panel(Coat.Iron,zinc,-n,p-lip,q-lip,q+X*GlassWidth-lip,p+X*GlassWidth-lip);
            }
            foreach(int i in new[]{0,8})Turn(rail+Arc(i),rail+Arc(i)+X*GlassWidth,.006f,.006f,zinc,Coat.Iron,6);
            for(int j=-4;j<=4;j++){
                float x=j*Bay;
                if(side>0&&x> -1.68f&&x<.58f)continue;
                Beam(new(x,GlassEave-.062f,side*GlassDepth*.5f),centre+X*x-Y*.047f,.023f,.02f,frame,Coat.Iron);
            }
            var spout=centre+X*(side*(a-.055f));
            var bottom=spout with {Y=.244f};
            Turn(spout-Y*.028f,spout-Y*.141f,.056f,.036f,frame);
            Turn(spout-Y*.137f,bottom,.036f,.036f,frame,Coat.Iron,12,false);
            var bend=nozzle-X*side*.043f;
            Turn(bottom,bend,.036f,.037f,frame,Coat.Iron,12,false);
            Turn(bend,nozzle,.037f,.037f,frame,Coat.Iron,12,false);
            Turn(nozzle-X*(side*.026f),nozzle,.041f,.042f,zinc,Coat.Iron,12,false);
            Turn(nozzle-X*(side*.014f),nozzle-X*(side*.012f),.034f,.035f,shadow);
            foreach(float y in new[]{.38f,1.21f,1.93f}){
                Turn(bottom with{Y=y},bottom with{Y=y+.029f},.042f,.042f,aluminium);
                Box(bottom.X,y+.013f,nozzle.Z-.042f*side,.027f,.034f,.071f,frame,Coat.Iron);
            }
        }
        void RidgeCover(){
            var ridge=Y*(GlassEave+GlassRise+.059f);
            float a=GlassWidth*.5f;
            for(int side=-1;side<=1;side+=2){
                var edge=ridge+Z*(side*.142f)-Y*.066f;
                Panel(Coat.Iron,aluminium,Y,ridge-X*a,ridge+X*a,edge+X*a,edge-X*a);
                Turn(edge-X*a,edge+X*a,.012f,.012f,zinc,Coat.Iron,6);
            }
            for(int i=-4;i<=4;i++){
                var p=ridge+X*(i*Bay);
                Turn(p,p+Y*.018f,.016f,.013f,zinc,Coat.Iron,6);
            }
        }

        public void RoofWindow(){
            var frame=new Color("54796c");
            var right=X*(Bay-.025f);
            Panel(Coat.Glass,new("9fcacc"),Y,-right+Lip,right+Lip,right,-right);
            foreach(int side in new[]{-1,1}){
                var start=side*right;
                Beam(start,start+Lip,.044f,.054f,frame,Coat.Iron);
                Turn(start*.56f-X*.084f,start*.56f+X*.084f,.036f,.036f,brass);
            }
            Beam(Lip-right,Lip+right,.052f,.055f,frame,Coat.Iron);
            Beam(-right,right,.047f,.045f,frame,Coat.Iron);
            Beam(Vector3.Zero,Lip,.029f,.042f,frame,Coat.Iron);
            Box(.364f,Lip.Y-.017f,Lip.Z,.056f,.056f,.047f,aluminium,Coat.Iron);
        }
        public void Scissor(float length){
            Beam(Vector3.Zero,Y*length,.024f,.017f,aluminium,Coat.Iron);
            Turn(-Z*.019f,Z*.019f,.021f,.021f,brass,Coat.Iron,8);
        }
        public void FloatLevel(){
            Turn(Vector3.Zero,Y*.88f,.015f,.015f,new("4193a0"),Coat.Stoneware,12);
        }

        public void GlassLeaf(){
            var colour=new Color("49685f");
            for(int side=-1;side<=1;side+=2){
                Box(.499f*side,1.207f,0,.061f,1.789f,.047f,colour,Coat.Iron);
                Box(0,1.207f+.863f*side,0,.962f,.063f,.045f,colour,Coat.Iron);
                Box(.391f*side,2.097f,0,.055f,.075f,.024f,zinc,Coat.Iron);
                Turn(new(.391f*side,2.126f,0),new(.391f*side,2.126f,.018f),.028f,.028f,iron,Coat.Iron,12);
                Turn(new(.391f*side,2.126f,.018f),new(.391f*side,2.126f,.024f),.01f,.01f,brass,Coat.Iron,8);
                Turn(new(.494f,1.143f+side*.119f,.018f),new(.494f,1.143f+side*.119f,.046f),.012f,.012f,brass);
            }
            Turn(new(.494f,1.018f,.046f),new(.494f,1.268f,.046f),.01f,.01f,brass);
            for(int r=0;r<8;r++)Box(0,.395f+r*.043f,.003f,.959f,.04f,.022f,Vary(colour),Coat.Iron);
            Box(0,.735f,0,.961f,.043f,.045f,colour,Coat.Iron);
            Panel(Coat.Glass,new("9fcacc"),Z,new(-.48f,.751f,0),new(.48f,.751f,0),new(.48f,2.05f,0),new(-.48f,2.05f,0));
        }

        // A wound flexible hose, stand, couplings and a marked bypass tube.
        public void HoseReel()
        {
            var enamel=new Color("38615b");
            var rubber=new Color("384943");
            var hub=new Vector3(.482f,.435f,.51f);
            foreach(float side in new[]{-1f,1f}){
                var bearing=hub+Z*(side*.146f);
                foreach(float s in new[]{-1f,1f}){
                    var foot=bearing-Y*.292f+X*(s*.165f);
                    Turn(foot,bearing,.016f,.017f,iron);
                    Turn(foot-Z*.047f,foot+Z*.047f,.022f,.022f,rubber);
                }
                var disk=hub+Z*(side*.104f);
                Turn(disk-Z*.012f,disk+Z*.012f,.247f,.247f,enamel,Coat.Iron,28);
                Turn(disk+Z*(side*.012f),disk+Z*(side*.019f),.181f,.167f,iron,Coat.Iron,22);
                for(int j=0;j<7;j++){
                    float a=j*Mathf.Tau/7;
                    var ray=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                    var p=disk+Z*(side*.019f);
                    Turn(p+ray*.039f,p+ray*.205f,.016f,.007f,brass,Coat.Iron,7,false);
                }
            }
            Turn(hub-Z*.182f,hub+Z*.181f,.038f,.038f,iron);
            Turn(hub+Z*.18f,hub+Z*.18f+Y*.117f,.015f,.013f,brass);
            Turn(hub+Z*.18f+Y*.117f,hub+Z*.294f+Y*.117f,.022f,.022f,rubber);
            var hose=new Color("b8903e");
            Vector3 Coil(float t)=>hub+new Vector3(-Mathf.Sin(t),Mathf.Cos(t),0)*.208f+Z*(.081f-.027f*t/Mathf.Tau);
            var last=Coil(0);
            for(int i=1;i<=144;i++){
                var next=Coil(i*Mathf.Tau/24);
                Turn(last,next,.013f,.013f,hose,Coat.Stoneware,7,false);
                last=next;
            }
            foreach(var p in new Vector3[]{new(.294f,.622f,.395f),new(.178f,.553f,.449f),new(.12f,.411f,.57f),
                new(.094f,.248f,.633f),new(-.024f,.165f,.682f),new(-.177f,.151f,.68f),new(-.298f,.212f,.68f),new(-.33f,.333f,.68f)}){
                Turn(last,p,.014f,.014f,hose,Coat.Stoneware,9);
                last=p;
            }
            Turn(last,new(-.33f,.403f,.68f),.026f,.028f,brass,Coat.Iron,12);
            Box(-.605f,.922f,.415f,.109f,.964f,.023f,chalk,Coat.Iron);
            for(int i=0;i<=12;i++)
                Box(-.572f,.484f+.88f*i/12,.43f,i%2==0?.041f:.024f,.005f,.003f,iron,Coat.Iron);
            foreach(float y in new[]{.462f,1.39f}){
                Turn(new(-.605f,y,.18f),new(-.605f,y,.453f),.022f,.022f,brass);
                Turn(new(-.605f,y-.024f,.451f),new(-.605f,y+.024f,.451f),.026f,.026f,brass);
            }
            Turn(new(-.605f,.484f,.451f),new(-.605f,1.366f,.451f),.021f,.021f,reflect,Coat.Glass,12,false);
        }
    }
}

public partial class WorldView
{
    readonly Dictionary<int,(MeshInstance3D Door,Architecture.RoofVent Vent)> panes=[];
    MeshInstance3D? gauge,wellGauge;
    internal float WellHeight=>wellGauge is {Visible:true}?wellGauge.Scale.Y:0;
    internal float WaterHeight=>gauge is {Visible:true}?gauge.Scale.Y:0;
    internal float Slide(int id)=>-panes[id].Door.Position.X;
    internal Architecture.RoofVent Vent(int id)=>panes[id].Vent;

    void GardenHardware(Valley v,float dt,bool paused)
    {
        static void Level(MeshInstance3D? tube,float fraction){
            if(tube==null)return;
            tube.Visible=fraction>.0001f;
            if(tube.Visible)tube.Scale=new(1,Math.Min(1,fraction),1);
        }
        var water=v.S.Water;
        float reserve=(float)water.Reserve,well=(float)water.Well;
        foreach(var a in v.S.People){
            var worker=people[a.Id];
            if(!worker.Visible)continue;
            reserve+=worker.ReserveChange;
            well+=worker.WellChange;
        }
        foreach(var figure in crew.Values){
            if(!figure.Visible)continue;
            reserve+=figure.ReserveChange;
            well+=figure.WellChange;
        }
        Level(gauge,reserve/water.TankCapacity);
        Level(wellGauge,well/water.WellCapacity);
        if(paused)return;
        foreach(var (id,(door,vent)) in panes){
            vent.Update(v);
            bool attend=false,inside=false;
            foreach(var person in v.S.People.Concat(CrewBodies(v))){
                if(person.Jobs.Count==0||person.Jobs[0].Id!=id)continue;
                var threshold=Grid(v.By(id)!.Door);
                if(Locate(person).DistanceSquaredTo(threshold)<4.84f)attend=true;
                if(person.Action=="water"&&person.At==person.Jobs[0].Goal&&person.Work>.09)inside=true;
            }
            float x=inside?-1.039f:Mathf.MoveToward(door.Position.X,attend?-1.039f:0,dt*1.51f);
            if(x!=door.Position.X)door.Position=new(x,0,door.Position.Z);
        }
    }
}
