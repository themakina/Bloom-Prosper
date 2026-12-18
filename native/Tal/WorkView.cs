using Godot;
namespace Tal;

public partial class WorldView
{
    readonly Dictionary<Cell,Site> bedSurface=[];
    // The topsoil ridges are the same function as in the actual mesh. Sample the skirts
    // of adjacent path tiles continuously, including the corner of a diagonal crossing.
    internal float Contact(float x,float z,bool boards=true){
        int i=Mathf.FloorToInt(x),j=Mathf.FloorToInt(z);
        if(valley.Hall.Contains(new(i,j)))return .014f;
        float terrain=Rise(x,z),dx=x-i-.5f,dz=z-j-.5f;
        if(bedSurface.TryGetValue(new(i,j),out var bed)){
            var local=new Vector3(x-(float)bed.X,0,z-(float)bed.Z);
            float baseY=Rise((float)bed.X,(float)bed.Z);
            if(bed.Form is {} form){
                float rimDistance=form.DistanceToRim(x,z);
                if(!form.Contains(x,z)&&rimDistance>.03f)return terrain;
                float height=boards&&rimDistance<.03f?Architecture.BoardTop:
                    Crops.GardenHeight(local.X,local.Z,Crops.Variant(valley.S.Seed,bed.At));
                return Math.Max(terrain,baseY+Architecture.BedLift(bed)+height);
            }
            if(bed.Kind=="glass"){
                local=local.Rotated(Vector3.Up,Mathf.DegToRad(bed.Degrees));
                if(Math.Abs(local.X)>1||Math.Abs(local.Z)>1){
                    if(Math.Abs(local.X)<.53f&&local.Z is >1.88f and <2.23f)return baseY+.139f;
                    return Math.Abs(local.X)<2.39f&&Math.Abs(local.Z)<=1.88f?baseY+.278f:terrain;
                }
            }
            baseY+=Architecture.BedLift(bed);
            // At an outer board the boot rests on the board, not in the gap
            // between the last soil sample and the meadow.
            var plot=local.Rotated(Vector3.Up,bed.Kind=="glass"?0:Mathf.DegToRad(bed.Degrees));
            float rim=Math.Max(Math.Abs(plot.X),Math.Abs(plot.Z));
            if(boards&&rim>=.908f){
                int side=Math.Abs(plot.X)>Math.Abs(plot.Z)?plot.X>0?1:3:plot.Z>0?0:2;
                float along=side switch{0=>plot.X,1=>-plot.Z,2=>-plot.X,_=>plot.Z};
                if((Architecture.BedEdges(bed,bedSurface)&(1<<(side*2+(along>0?1:0))))!=0)
                    terrain=Math.Max(terrain,baseY+Architecture.BoardTop*Mathf.SmoothStep(.908f,.961f,rim));
            }
            return Math.Max(terrain,baseY+Crops.Topsoil(plot.X,plot.Z,Crops.Variant(valley.S.Seed,bed.At)));
        }
        float P(int a,int b)=>valley.Map.Speed(new(a,b))>1.5?.075f:0;
        float here=P(i,j);
        float u=Mathf.SmoothStep(.32f,.68f,Math.Abs(dx));
        float v=Mathf.SmoothStep(.32f,.68f,Math.Abs(dz));
        if(u==0&&v==0)return terrain+here;
        int ix=i+Math.Sign(dx),jz=j+Math.Sign(dz);
        return terrain+Mathf.Lerp(Mathf.Lerp(here,P(ix,j),u),Mathf.Lerp(P(i,jz),P(ix,jz),u),v);
    }
    // The body shifts its weight over a stride, including at a diagonal corner.
    // Boots, tools and water still sample the actual surface under each point.
    internal float WalkingHeight(float x,float z){
        int i=Mathf.FloorToInt(x-.5f),j=Mathf.FloorToInt(z-.5f);
        bool Field(int a,int b)=>bedSurface.GetValueOrDefault(new(a,b))?.Raised==true;
        if(!Field(i,j)&&!Field(i+1,j)&&!Field(i,j+1)&&!Field(i+1,j+1))return Contact(x,z);
        float u=Mathf.SmoothStep(.14f,.86f,x-i-.5f);
        float v=Mathf.SmoothStep(.14f,.86f,z-j-.5f);
        float Step(int a,int b)=>Contact(Math.Clamp(x,a+.0001f,a+.9999f),
            Math.Clamp(z,b+.0001f,b+.9999f),boards:false);
        float Row(int b)=>u==0?Step(i,b):u==1?Step(i+1,b):Mathf.Lerp(Step(i,b),Step(i+1,b),u);
        return v==0?Row(j):v==1?Row(j+1):Mathf.Lerp(Row(j),Row(j+1),v);
    }
    internal Person Actor(Agent a)=>people[a.Id];
    (Vector3 point,float distance,float pitch,float yaw)? beforeWork;
    internal bool InCloseUp=>beforeWork!=null&&Follow;
    internal void CloseUp(Agent a){
        var previous=beforeWork??(Target,Distance,Pitch,Yaw);
        Track(a);beforeWork=previous;
        // A single deliberate cut-in. Keep the chosen side through subsequent turns.
        Distance=4.15f;Pitch=.36f;
        float facing=FigureOf(valley,a)?.Rotation.Y??0;
        var job=a.Jobs.FirstOrDefault();
        if(job!=null&&a.Next==null){
            var look=job.Tool=="hoe"?new Vector3(1,0,1):
                valley.By(job.Id) is {} target?Locate(target)-Locate(a):Vector3.Zero;
            if(look.LengthSquared()>.01f)facing=Mathf.Atan2(look.X,look.Z);
        }
        // A break is watched at the chair, from the front like any other work.
        var stand=Locate(a);
        if(Person.Break(valley,a) is {} seat){facing=seat.Facing;stand=seat.Chair;}
        bool handHarvest=job?.Tool=="harvest"&&!valley.HasBarrow;
        if(handHarvest)Pitch=.5f;
        float score=float.PositiveInfinity;
        foreach(float turn in new[]{-1.11f,1.11f,-1.73f,1.73f,-.58f,.58f,2.7f}){
            float yaw=facing+(handHarvest?-turn:turn);
            float cost=Math.Abs(Math.Abs(turn)-1.11f);
            var axis=new Vector3(MathF.Sin(yaw),0,MathF.Cos(yaw));
            for(int i=1;i<=9;i++){
                var p=stand+axis*(.5f*i);
                if(!valley.Map.Free(new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Z))))cost+=2;
            }
            if(cost<score){score=cost;Yaw=yaw;}
        }
    }
    internal void ToggleFollow(){
        if(InCloseUp)StopCloseUp();
        else Follow=!Follow;
    }
    internal void StopCloseUp(){
        if(beforeWork is not {} saved)return;
        Focus(saved.point,saved.distance);Pitch=saved.pitch;Yaw=saved.yaw;
    }
}

public partial class Person
{
    readonly bool[] planted=new bool[2];
    internal void LeaveTracks(WindField field,float time,bool soft)
    {
        for(int i=0;i<2;i++){
            var side=sides[i];
            bool landing=!planted[i]&&side.Stance;
            planted[i]=side.Stance;
            if(!landing||!soft)continue;
            var pose=Transform*side.Boot.Transform;
            var sole=pose*new Vector3(0,-.091f,.061f);
            float support=floor!.Contact(sole.X,sole.Z);
            if(Math.Abs(support-sole.Y)<.029f)field.Print(sole,pose.Basis.Z,time);
        }
    }

    WorldView? floor;
    bool details;
    bool waterDetail;
    internal void Place(WorldView world,Vector3 position){
        floor=world;
        position.Y=world.WalkingHeight(position.X,position.Z);
        Position=position;
        float squared=world.Eye.Position.DistanceSquaredTo(position);
        details=squared<22*22;
        waterDetail=squared<42*42;
    }
    float LocalFloor(Vector3 point){
        var p=Position+Basis*point;
        return floor==null?0:SeatFloor(floor.Contact(p.X,p.Z)-Position.Y);
    }
    Basis FootSupport(ref Vector3 ankle,float yaw,float toe){
        Basis facing=Twist(yaw);
        if(floor==null)return facing*Pitch(toe);
        var heel=ankle-facing.Z*.076f;
        var tip=ankle+facing.Z*.198f;
        float behind=LocalFloor(heel),ahead=LocalFloor(tip);
        float incline=Math.Clamp(MathF.Atan2(behind-ahead,.274f),-.45f,.45f);
        float bank=details?Math.Clamp(MathF.Atan2(LocalFloor(ankle+facing.X*.07f)-LocalFloor(ankle-facing.X*.07f),.14f),-.29f,.29f):0;
        var pose=facing*Roll(bank)*Pitch(incline+toe);
        float support=Math.Max(behind-(pose*new Vector3(0,-.091f,-.076f)).Y,
                               ahead-(pose*new Vector3(0,-.091f,.198f)).Y);
        ankle.Y+=Math.Clamp(support-.091f-RollContact(toe).Y,-.15f,.17f);
        return pose;
    }
}

public partial class Person
{
    static readonly Color Sparkle=new("e1faff"),Stream=new("86c7d9"),Splash=new("c3e6ee"),
        Kernel=new("e8bd6d"),Clay=new("895738"),Earth=new("5e3b27");
    internal decimal Dose;
    internal float Phase {get;private set;}
    internal int Specks=>spray?.VisibleInstanceCount??0;
    internal int Splashes {get;private set;}
    internal float SplashHeight {get;private set;}
    internal Vector3 FirstDrop {get;private set;}
    MultiMesh? spray;
    // At most one extra draw per active worker. No simulated time, random state,
    // free-running emitters or stock changes live in this visual layer.
    void PrepareSpray(){
        var grain=new Skin();grain.Dot("ffffff",0,0,0,10,10,10,5);
        spray=new MultiMesh{
            TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,UseColors=true,
            Mesh=grain.Bake(new StandardMaterial3D{VertexColorUseAsAlbedo=true,VertexColorIsSrgb=true,Roughness=.46f}),
            InstanceCount=144,VisibleInstanceCount=0
        };
        AddChild(new MultiMeshInstance3D{Name="Handarbeit",Multimesh=spray,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,CustomAabb=new Aabb(-1,-.45f,-.5f,2,2.4f,2.6f)});
    }

    void SurfaceAction(string action,float p,float envelope){
        Phase=p;Splashes=0;SplashHeight=0;
        bool pour=(action is "water" or "hen_water" or "store")&&change<0;
        bool fill=action=="fill"&&change>0&&atTap;
        bool earth=action=="hoe",seed=action=="sow",compost=action=="feed";
        if(!(pour||fill?waterDetail:details)||(!earth&&!pour&&!seed&&!compost&&!fill)||envelope<.34f){
            if(spray!=null&&Specks>0)spray.VisibleInstanceCount=0;
            return;
        }
        if(spray==null)PrepareSpray();
        int count=0;
        void Bead(Vector3 at,Vector3 velocity,float size,float stretch,Color tint){
            if(count>=spray!.InstanceCount)return;
            Basis axes=Upright(velocity.Normalized());
            if(count==0)FirstDrop=at;
            spray.SetInstanceTransform(count,new Transform3D(new Basis(axes.X*size,axes.Y*stretch,axes.Z*size),at));
            spray.SetInstanceColor(count++,tint);
        }
        if(fill&&Flowing(p,true)){
            var end=FillSurface;
            // Even while taking a step the water starts at the fixed brass lip.
            Impact=Position+Basis*end;
            for(int n=0;n<29;n++){
                float u=(n+(p*18%1))/29;
                var flow=source.Lerp(end,u);
                flow.Y=Mathf.Lerp(source.Y,end.Y,u*(.29f+.71f*u));
                float r=(1.39f-u*.31f)*Math.Clamp(MathF.Sqrt(change*.5f),.47f,1);
                Bead(flow,(end-source).Normalized(),r,1.47f,n%7==0?Sparkle:Stream);
            }
        }else if(pour&&Flowing(p,false)&&action=="store"&&atTap){
            // The bowl's strainer sits below the rim. Solve a falling arc from
            // the tilted rose to it, independently of the direction of the door.
            var start=can.Transform*RoseTip;
            var end=source-Up*.024f;
            float duration=MathF.Sqrt(Math.Max(.01f,start.Y-end.Y)/4.905f);
            Impact=Position+Basis*end;
            for(int i=0;i<8;i++){
                var hole=can.Transform*Nozzle(i);
                var fan=new Vector3(Port(i).X,0,Port(i).Y)*1.21f;
                var velocity=(end+fan-hole)/duration+Up*(4.905f*duration);
                for(int j=0;j<10;j++){
                    float u=(j+(p*6.79f+.37f*i)%1)/10;
                    float t=u*duration;
                    var point=hole+velocity*t-Up*(4.905f*t*t);
                    Bead(point,velocity-Up*(9.81f*t),.65f,1.81f,(i+j)%3==0?Sparkle:Stream);
                }
            }
        }else if(pour&&Flowing(p,false)){
            Vector3 centre=default;
            float force=PourStrength;
            int jets=Math.Clamp(2+(int)MathF.Ceiling(13*force),3,15);
            for(int i=0;i<jets;i++){
                var port=Port(i);
                float r=port.Length()/.0435f;
                var fan=new Vector3(port.X,0,port.Y)/.0435f;
                var source=can.Transform*Nozzle(i);
                // Ballistic arcs start at holes of the moving rose. Use the
                // terrain height at impact to solve flight time twice on slopes.
                var velocity=Front*((glassVisit?1.35f:.91f)+MathF.Min(.28f,(float)Dose*.02f))+fan*(.21f+.32f*force)-Up*.47f;
                float TimeTo(float y)=>(velocity.Y+MathF.Sqrt(velocity.Y*velocity.Y+
                    19.62f*MathF.Max(.002f,source.Y-y)))/9.81f;
                float duration=TimeTo(LocalFloor(source)+.009f);
                var target=source+velocity*duration;
                duration=TimeTo(LocalFloor(target)+.009f);
                target=source+velocity*duration;
                target.Y=LocalFloor(target)+.009f;
                centre+=target;
                float age=(p*5.62f+.618f*i)%1;
                for(int j=0;j<7;j++){
                    float u=(j+age)/7;
                    float seconds=u*duration;
                    var point=source+velocity*seconds-Up*(4.905f*seconds*seconds);
                    var dir=velocity-Up*(9.81f*seconds);
                    Bead(point,dir,(.31f+.17f*force)+.13f*r,(1.27f+.85f*force)-.61f*u,(i+j)%3==0?Sparkle:Stream);
                }
                // The rebound inherits part of the incident speed. The second
                // ground sample drops the bead as soon as it meets a ridge.
                float incident=9.81f*duration-velocity.Y;
                float lift=incident*(.089f+.071f*force+.112f*r);
                var rebound=fan*(.21f+.14f*incident)+Up*lift;
                float time=age*(lift/4.905f);
                var sprayAt=target+rebound*time-Up*(4.905f*time*time);
                float above=sprayAt.Y-LocalFloor(sprayAt);
                if(above>.003f){
                    float size=(.78f-.28f*r)*(1-.56f*age);
                    Bead(sprayAt,rebound-Up*(9.81f*time),size,size*(1.22f+.24f*age),Splash);
                    Splashes++;
                    SplashHeight=Math.Max(SplashHeight,above);
                }
            }
            centre/=jets;centre.Y=LocalFloor(centre)+.009f;
            Impact=Position+Basis*centre;
        }else if(!pour&&!fill){
            // Two contacts a stroke cycle. In sowing, wait for the fingers to leave the packet.
            float cycle=(2*p)%1;
            var point=earth?hoe.Position:sides[0].Grip-Up*.021f;
            for(int i=0;i<24;i++){
                float t=(cycle-(earth?.40f:seed?.692f:.32f)-i*.0041f)/(earth?.34f:.24f);
                if(t<0||t>=1)continue;
                float a=i*2.399963f;
                var scatter=new Vector3(MathF.Cos(a),0,MathF.Sin(a))*(.105f+.008f*i);
                var target=point+scatter+(earth?-Front:Front)*.095f;
                target.Y=LocalFloor(target)+.014f;
                if(earth){point.Y=target.Y+.025f;point.Z=.859f;}
                var at=point.Lerp(target,t);
                at.Y+=(earth?.101f:seed?.038f:.061f)*MathF.Sin(MathF.PI*t);
                float sz=(seed?.63f:1.55f)*(.72f+.08f*(i%7))*Smooth((1-t)*5);
                Bead(at,scatter,sz,sz*1.6f,seed?Kernel:i%2==0?Clay:Earth);
            }
        }
        spray!.VisibleInstanceCount=count;
    }
}
