using Godot;
namespace Tal;

public partial class Person
{
    Node3D level=null!;
    float startingLitres,change,capacity;
    bool fromWell,glassVisit;
    float stepIn;
    internal Vector3 Impact {get;private set;}
    // The path ends at the door. A short forward and backward step belongs to
    // the work animation only. Its phase is also reconstructed after a load.
    internal Vector3 WorkPosition(Valley v,Agent a){
        var at=WorldView.Locate(a);
        glassVisit=false;stepIn=0;
        if(a.Action!="water"||a.Jobs.FirstOrDefault() is not {Tool:"water"} job||
            v.By(job.Id) is not {Kind:"glass"} house||a.At!=house.Door||a.Next!=null)return at;
        glassVisit=true;
        float phase=(float)(a.Work/Valley.Length(job));
        stepIn=Smooth(phase/.274f)*Smooth((1-phase)/.274f);
        var normal=Vector3.Back.Rotated(Up,Mathf.DegToRad(-house.Degrees));
        return at.Lerp(WorldView.Locate(house)+normal*1.41f,stepIn);
    }
    static float FlowPhase(float p,bool filling)=>filling?(p-.09f)/.82f:(p-.155f)/.69f;
    static bool Flowing(float p,bool filling)=>FlowPhase(p,filling) is >0 and <1;
    Vector3 source;
    internal float RenderedLitres {get;private set;}
    internal float AppliedLitres=>Math.Max(0,startingLitres-RenderedLitres);

    // Doses are projections only. The farm debits water once the task finishes.
    internal void WaterMotion(Valley v,TaskOrder? job)
    {
        var water=v.S.Water;
        startingLitres=(float)water.Can;
        capacity=water.LitresPerCan;
        fromWell=job?.Tool is "fill" or "draw_well";
        change=job?.Tool switch{
            "fill"=>(float)Math.Min(water.Well,water.LitresPerCan-water.Can),
            "draw_well" or "draw_tank"=>job.Units*.1f,
            "store"=>(float)-Math.Min(water.Can,water.TankCapacity-water.Reserve),
            "purify"=>0,
            _=>(float)-Dose
        };
        if(change<=0||job==null||v.By(job.Id) is not {} tap)return;
        var origin=WorldView.Locate(tap);
        origin.Y=(float)v.Elevation(tap.X,tap.Z);
        var local=fromWell?new Vector3(0,.994f,.148f):new Vector3(-.33f,.529f,.692f);
        source=Basis.Inverse()*(origin+new Basis(Up,Mathf.DegToRad(-tap.Degrees))*local-Position);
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
        level.Transform=new(Upright(gravity).Scaled(new Vector3(amount,1,amount)),
            new(0,Mathf.Lerp(-.112f,.103f,fraction)-slope*.034f,.022f*slope));
    }
}
