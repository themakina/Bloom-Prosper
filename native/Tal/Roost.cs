using Godot;
using static System.MathF;

namespace Tal;

public partial class BirdView
{
    // The two approach lanes lie outside the walking grid. A visit retains
    // its original reservation. Rations are consumed by the farm at night.
    sealed partial class Actor
    {
        readonly MeshInstance3D[] wings=new MeshInstance3D[2];
        float repose,ruffle,soaked,visit=-1;
        int serving;
        public bool Resting=>repose>.92f;
        public bool Feeding=>serving==4&&visit is >2.2f and <3.9f;
        public bool Drinking=>serving==5&&visit is >2.2f and <3.9f;
        public bool Sound=>Root.Transform.IsFinite()&&wings.All(w=>w.Transform.IsFinite())&&
            neck.Transform.IsFinite()&&head.Transform.IsFinite();
        bool bowlChecked;
        float sip,contactPhase,level;
        static readonly Vector3 Bill=new(0,-.017f,.094f);
        public bool Touching=>contactPhase>.9999f&&serving>0;
        public bool AtSurface()
        {
            var bill=Root.Transform*(head.Transform*Bill);
            float u=(bill.X-(serving==4?1.6f:2.28f))/.215f;
            float v=(bill.Z+.26f)/.116f;
            return Abs(bill.Y-level)<.001f&&u*u+v*v<1;
        }
        float NeckAngle(float pitch,Vector3 pivot,Basis face)
        {
            if(contactPhase==0)return pitch;
            float y=level/scale-pivot.Y-(face*Bill).Y;
            float target=Acos(Math.Clamp(y/Sqrt(.142f*.142f+.063f*.063f),-1,1))-Atan2(.063f,.142f);
            return Mathf.Lerp(pitch,target,contactPhase);
        }

        bool Activity(Flock family,bool night,bool rain,float dt,ref float walk)
        {
            soaked=Mathf.MoveToward(soaked,rain?1:0,dt*.8f);
            bool settle=night&&next<0&&visit<0;
            repose=Mathf.MoveToward(repose,settle?1:0,dt*(settle?.73f:1.1f));
            if(settle||repose>.001f)return true;
            if(next>=0||spot is not (4 or 5))return false;
            if(!bowlChecked){
                bowlChecked=true;
                if(variant<4&&(spot==4?family.Feed:family.Water)>0){
                    visit=0;serving=spot;
                }
            }
            if(visit<0)return false;
            visit+=dt;
            int units=serving==4?family.Feed:family.Water;
            var start=Point(spot);
            var goal=new Vector3(serving==4?1.6f:2.28f,0,-.26f);
            // Keep the breast clear of the rolled steel rim. The approaching
            // bird takes a short backwards step after the final beak contact.
            var direction=(goal-start).Normalized();
            var beside=goal-direction*(.103f+.238f*scale);
            float aim=Atan2(direction.X,direction.Z);
            yaw+=ClampTurn(aim,dt);
            float distance=Smooth((visit-.84f)/1.12f)*Smooth((5.38f-visit)/1.25f);
            var position=start.Lerp(beside,distance);
            float stride=Root.Position.DistanceTo(position);
            step+=stride/(.265f*scale)*(visit>4?-1:1);
            step+=step<0?1:0;
            Root.Position=position;
            walk=dt<=0?0:Smooth(stride/(dt*.31f));
            float phase=visit-2.1f;
            float contact=Smooth(phase/.27f)*Smooth((3.99f-visit)/.22f);
            float lift=.5f+.5f*Cos(phase*(serving==4?11.9f:5.81f));
            contactPhase=units>0?contact*Smooth((.34f-lift)*7):0;
            level=.021f+units*.026f+(serving==4?.017f:.001f);
            sip=units==0?0:contact*(.86f-.035f*units-(serving==4?.16f:.52f)*lift);
            if(visit>=5.38f){visit=-1;serving=0;sip=0;}
            return true;
        }
        float ClampTurn(float target,float dt)=>Math.Clamp(Mathf.AngleDifference(yaw,target),-dt*4.3f,dt*4.3f);
        void Feathers(float walk,float dip,bool brood)
        {
            float phase=(clock+Id*.923f)%(soaked>.6f?5.3f:10.6f);
            float shake=Smooth(phase/.26f)*Smooth((1.38f-phase)/.36f);
            ruffle=shake*(1-walk)*(1-dip)*(brood?0:1-repose);
            for(int i=0;i<2;i++){
                int sign=2*i-1;
                var hinge=new Vector3(.085f*sign,.052f,.048f);
                float open=.047f*walk+.058f*soaked+ruffle*(.33f+.23f*Sin(clock*25+sign*.18f));
                var turn=new Basis(Front,sign*open)*Yaw(-sign*open*.57f);
                wings[i].Transform=body.Transform*new Transform3D(turn,hinge-turn*hinge);
            }
        }
    }

    internal int Contacts()
    {
        int n=0;
        foreach(var bird in flockView)if(bird.Touching){
            if(!bird.AtSurface())throw new InvalidOperationException("Kein Schnabelkontakt am Trog");
            n++;
        }
        return n;
    }

    internal (int Asleep,int Food,int Water,bool Sound) ActivityCheck()=>(
        flockView.Count(v=>v.Resting),flockView.Count(v=>v.Feeding),flockView.Count(v=>v.Drinking),flockView.All(v=>v.Sound));
}
