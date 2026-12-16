using Godot;

namespace Tal;

public partial class Person
{
    static ArrayMesh Glove(string skin,int i,bool closed,Material material)
    {
        int s=1-2*i;
        var arm=new Skin();
        arm.Form(skin,new(26,35,39),new(-31,45,49),new(-87,45,44),new(-212,28,30),new(-262,28,27));
        arm.Form("ac7949",new(-220,37,37),new(-270,31,30),new(-288,28,40),
            new(-312,27,41),new(-326,23,34));
        for(int f=0;f<4;f++){
            float z=(f-1.5f)*19,len=f switch{0=>43,1=>54,2=>59,_=>52};
            string leather=f%2==0?"b47f50":"a77548";
            if(closed){
                var knuckle=new Vector3(-s*17,-323,z);
                var joint=new Vector3(-s*6,-341,z);
                var end=new Vector3(s*(14+len*.12f),-337,z);
                arm.Rod(leather,new(-s*15,-301,z),knuckle,12,11);
                arm.Rod(leather,knuckle,joint,11,11);
                arm.Rod(leather,joint,end,10,10);
                arm.Rod("935e39",end,new(s*24,-321,z),10,8);
                arm.Dot("c29564",-s*15,-325,z,9,9,9);
            }else{
                // Resting fingers have a slight curl and splay. Keep the
                // fitted grip above independent of this relaxed pose.
                var knuckle=new Vector3(-3*s,-313,z);
                var joint=new Vector3(1*s,-313-len*.55f,z*1.14f);
                var tip=new Vector3((11-f)*s,-310-len,z*1.19f);
                arm.Rod(leather,knuckle,joint,11.8f,9.3f);
                arm.Rod(leather,joint,tip,9.8f,8.7f);
                arm.Dot("955d37",tip.X,tip.Y,tip.Z,8.6f,9,8.6f);
                arm.Trim("cf9b61",new(0,0,.98f),new(-s,0,0),
                    knuckle-Vector3.Right*(s*11.83f),joint-Vector3.Right*(s*9.88f),tip-Vector3.Right*(s*8.81f));
            }
        }
        arm.Form("935e39",new(-286,28,40),new(-291,29,41));
        arm.Trim("c98c5d",new(0,0,2.1f),new(-s,0,0),new(-35*s,-239,2),
            new(-33*s,-259,3),new(-29*s,-279,4),new(-29*s,-310,1));
        arm.Dot("bd8e66",s*22,-301,27,15,closed?27:34,16);
        if(!closed)arm.Rod("b88550",new(s*23,-314,27),new(s*34,-328,19),13,10);
        if(closed)arm.Rod("b88550",new(s*28,-293,25),new(s*32,-318,7),13,11);
        arm.Form(Leather,new(-207,39,40),new(-233,39,39));
        arm.Form(Copper,new(-225,40,41),new(-230,40,40));
        return arm.Bake(material);
    }

    Vector3 WorkGrip(string action,int sign)=>action switch{
        "hoe"=>hoe.Transform*new Vector3(0,sign<0?.784f:1.032f,0),
        "water" or "fill" or "store" or "hen_water" or "carry_can" or "hold_can"=>can.Transform*(sign<0?new Vector3(-.08f,.23f,.008f):new Vector3(.021f,.112f,-.208f)),
        _=>ToolGrip(action,sign)
    };

    // Project the rigid implement into the intersection of both reach spheres
    // before solving either arm. Adjustment never stretches a bone or handle.
    void FitHands(string action,Node3D tool,Vector3 spine,Basis torso,float blend)
    {
        var l=WorkGrip(action,-1);var r=WorkGrip(action,1);
        var a=spine+torso*new Vector3(-width,.429f,0);
        var b=spine+torso*new Vector3(width,.429f,0);
        var delta=(sides[0].FromGrip+sides[1].FromGrip-l-r)*((1-blend)*.5f);
        static Vector3 BringBack(Vector3 v)=>v.LimitLength(.6215f)-v;
        for(int i=0;i<7;i++){
            var previous=delta;
            delta+=BringBack(l+delta-a);
            delta+=BringBack(r+delta-b);
            if(previous.DistanceSquaredTo(delta)<1e-10f)break;
        }
        tool.Position+=delta;
        if(action is "prune" or "nurse")accessory.Position+=delta;
    }
    bool grasping;
    void SetGrasp(bool next)
    {
        if(grasping==next)return;
        grasping=next;
        for(int i=0;i<2;i++)
            ((MeshInstance3D)sides[i].Arm).Mesh=outfit[(next?"Griff":"Handschuh")+i];
    }
}
