using Godot;
namespace Tal;

public static partial class Architecture
{
    // Shared by the terrace model and the seated figure, in model metres.
    internal static readonly Vector3 TerraceTable=new(.14f,.076f,.073f);
    internal static readonly Vector2 TerraceChair=new(-.792f,.055f);
    internal const float TerraceChairTurn=1.77f,TerraceSeatTop=.452f;
}

public partial class Person
{
    // A break belongs to the work animation, like the step to the tap. The path ends
    // at the entrance. The figure crosses the paving, sits down sideways and returns.
    // Every phase follows the order progress, so a reloaded break resumes in the same pose.
    const float SeatWalk=.085f,SeatLower=.05f,HipAboveSeat=.085f;
    float seat,seatIn,seatApproach,seatHeading,seatHold,deck,deckHeight;
    internal bool Seated=>seat>.98f;
    internal float SeatShare=>seat;
    internal float HipHeight=>hips.Position.Y;
    internal Vector3 BootSole(int side)=>Transform*(sides[side].Boot.Transform*new Vector3(0,-.091f,.061f));
    // The way from the entrance to the chair depends only on the order, so the camera
    // and the name plate find the drawn figure without asking the model.
    internal readonly record struct SeatRoute(Site Place,Basis Frame,Vector3 Beside,Vector3 Chair,float Facing,float Progress){
        internal float In=>Smooth(Progress/SeatWalk)*Smooth((1-Progress)/SeatWalk);
        internal float Down=>Smooth((Progress-SeatWalk)/SeatLower)*Smooth((1-Progress-SeatWalk)/SeatLower);
        internal Vector3 Point(Vector3 at)=>at.Lerp(Beside,In).Lerp(Chair,Down);
    }
    internal static SeatRoute? Break(Valley v,Agent a){
        if(a.Next!=null||a.Action!="sit"||a.Jobs.FirstOrDefault() is not {Tool:"sit"} job||
            v.By(job.Id) is not {Kind:"terrace"} place||a.At!=place.Door)return null;
        var frame=new Basis(Up,Mathf.DegToRad(-place.Degrees));
        var chairFrame=frame*new Basis(Up,Architecture.TerraceChairTurn);
        var table=Architecture.TerraceTable;
        var chair=WorldView.Locate(place)+frame*new Vector3(table.X+Architecture.TerraceChair.X,0,table.Z+Architecture.TerraceChair.Y)-chairFrame.Z*.04f;
        // The entrance lies on the model's +Z side, which is the chair's right.
        return new(place,frame,chair-chairFrame.X*.56f,chair,Mathf.Atan2(chairFrame.Z.X,chairFrame.Z.Z),(float)(a.Work/Valley.Length(job)));
    }
    // Where the figure is drawn: on the way to the chair during a break, otherwise at its logical place.
    internal static Vector3 Drawn(Valley v,Agent a)=>Break(v,a) is {} route?route.Point(WorldView.Locate(a)):WorldView.Locate(a);
    bool SeatStep(Valley v,Agent a,ref Vector3 at){
        seat=seatIn=seatApproach=seatHold=deck=deckHeight=0;
        if(Break(v,a) is not {} route)return false;
        var place=route.Place;
        seatIn=route.In;seat=route.Down;
        seatApproach=at.DistanceTo(route.Beside);
        var position=route.Point(at);
        var local=route.Frame.Inverse()*(position-WorldView.Locate(place));
        deck=Smooth((1.6f-MathF.Abs(local.Z))/.24f)*Smooth((2.105f-MathF.Abs(local.X))/.24f);
        float ground=floor?.Contact(position.X,position.Z)??(float)v.Elevation(position.X,position.Z);
        deckHeight=(float)v.Elevation(place.X,place.Z)+Architecture.TerraceTable.Y-ground;
        var way=route.Progress<.5f?route.Beside-at:at-route.Beside;
        seatHeading=Mathf.LerpAngle(Mathf.Atan2(way.X,way.Z),route.Facing,seat);
        seatHold=Smooth(seatIn*5);
        at=position;
        return true;
    }
    // The body turns with the path and then with the chair, independent of the general work heading.
    void SeatHeading(ref float walkMetres,ref float walking){
        if(seatHold<=0)return;
        Rotation=new(0,Mathf.LerpAngle(Rotation.Y,seatHeading,seatHold),0);
        walkMetres+=seatApproach*seatIn;
        walking=MathF.Sin(seatIn*MathF.PI)*(1-seat);
    }
    void SeatHips(ref Vector3 origin,ref Basis waist,float breath){
        if(deck<=0)return;
        origin.Y+=deckHeight*deck;
        if(seat<=0)return;
        origin=origin.Lerp(new(0,deckHeight+Architecture.TerraceSeatTop+HipAboveSeat+.003f*breath,0),seat);
        waist=waist.Slerp(Pitch(-.11f),seat);
    }
    Vector3 SeatFoot(int side,Vector3 ankle)=>seat<=0?ankle:ankle.Lerp(new(side*.105f,.091f,.3f),seat);
    Vector3 SeatHand(int side,Vector3 origin,Vector3 palm)=>seat<=0?palm:palm.Lerp(origin+new Vector3(side*.118f,.088f,.245f),seat);
    float SeatFloor(float ground)=>deck<=0?ground:Mathf.Lerp(ground,deckHeight,deck);
}
