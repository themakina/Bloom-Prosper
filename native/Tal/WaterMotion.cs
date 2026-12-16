using Godot;
namespace Tal;

public partial class Person
{
    Node3D level=null!;
    float startingLitres,change,capacity;
    bool atTap,glassVisit,transferring;
    float stepIn,approach;
    internal Vector3? Fixture {get;private set;}
    internal bool CarryingCan=>previousAction is "carry_can" or "hold_can"&&can.Visible;
    internal float ReserveChange=>transferring&&can.Visible?startingLitres-RenderedLitres:0;
    internal Vector3 Inlet=>Position+Basis*(can.Transform*new Vector3(0,.134f,.044f));
    internal Vector3 Impact {get;private set;}
    // The path ends at the door. A short forward and backward step belongs to
    // the work animation only. Its phase is also reconstructed after a load.
    internal Vector3 WorkPosition(Valley v,Agent a){
        var at=WorldView.Locate(a);
        atTap=glassVisit=false;stepIn=approach=0;Fixture=null;
        if(a.Next!=null||a.Jobs.FirstOrDefault() is not {} job||job.Tool!=a.Action||
            job.Tool is not ("water" or "fill" or "draw_well" or "purify" or "draw_tank" or "store")||
            v.By(job.Id) is not {} house||a.At!=house.Door)return at;
        float phase=(float)(a.Work/Valley.Length(job));
        if(job.Tool!="water"){
            atTap=true;
            bool pour=job.Tool=="store";
            var mount=pour?Architecture.ReturnBowl:house.Kind=="well"?Architecture.WellLip:Architecture.TapLip;
            var frame=new Basis(Up,Mathf.DegToRad(-house.Degrees));
            var lip=WorldView.Locate(house)+frame*mount;
            var stance=lip+frame.Z*(pour?.98f:.39f);
            stance.Y=at.Y;
            lip.Y+=(float)v.Elevation(house.X,house.Z);
            Fixture=lip;
            stepIn=Smooth(phase/.215f)*Smooth((1-phase)/.215f);
            approach=at.DistanceTo(stance);
            return at.Lerp(stance,stepIn);
        }
        if(house.Kind!="glass")return at;
        glassVisit=true;
        stepIn=Smooth(phase/.274f)*Smooth((1-phase)/.274f);
        var normal=Vector3.Back.Rotated(Up,Mathf.DegToRad(-house.Degrees));
        return at.Lerp(WorldView.Locate(house)+normal*1.41f,stepIn);
    }
    float FlowPhase(float p,bool filling)=>atTap?(p-.22f)/.56f:filling?(p-.09f)/.82f:(p-.155f)/.69f;
    bool Flowing(float p,bool filling)=>FlowPhase(p,filling) is >0 and <1;
    Vector3 source;
    internal float RenderedLitres {get;private set;}
    internal float AppliedLitres=>Math.Max(0,startingLitres-RenderedLitres);

    // Doses are projections only. The farm debits water once the task finishes.
    internal void WaterMotion(Valley v,TaskOrder? job,bool carry)
    {
        var water=v.S.Water;
        startingLitres=(float)water.Can;
        capacity=water.LitresPerCan;
        transferring=job?.Tool is "draw_tank" or "store";
        change=carry?0:job?.Tool switch{
            "fill"=>(float)Math.Min(water.Well,water.LitresPerCan-water.Can),
            "draw_well" or "draw_tank" or "purify"=>job.Units*.1f,
            "store"=>(float)-Math.Min(water.Can,water.TankCapacity-water.Reserve),
            _=>(float)-Dose
        };
        if(Fixture is {} tap)source=Basis.Inverse()*(tap-Position);
    }
    void ShowLevel(float progress)
    {
        if(!can.Visible)return;
        float open=Smooth(Math.Clamp(FlowPhase(progress,change>0),0,1));
        RenderedLitres=Math.Clamp(startingLitres+change*open,0,capacity);
        level.Visible=RenderedLitres>.01f;
        if(!level.Visible)return;
        float fraction=RenderedLitres/Math.Max(.1f,capacity);
        var gravity=can.Basis.Inverse()*Up;
        float slope=1-gravity.Y;
        float amount=Math.Clamp(1-.72f*slope,.53f,1);
        level.Transform=new(Upright(gravity)*Basis.FromScale(new Vector3(amount,1,amount)),
            new(0,Mathf.Lerp(-.112f,.103f,fraction)-slope*.034f,.022f*slope));
    }
}
