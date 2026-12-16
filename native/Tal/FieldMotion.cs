using Godot;
namespace Tal;

public partial class Person
{
    static void Oilskin(Dictionary<string,ArrayMesh> kit,Material material,float width,int variant)
    {
        float w=width*1000;
        string tint=(variant%4) switch{0=>"d6a039",1=>"37736a",2=>"446675",_=>"b76439"};
        string lining="2b474c",tape="c2d0bc";
        var shell=new Skin();
        shell.Form(tint,new(45,174,136,-8),new(72,175,135,-8),new(99,161,126),
            new(151,166,121),new(193,162,127),new(233,158,119),new(297,w-4,136,2),
            new(381,w,138,4),new(437,w+8,119),new(466,w-13,98),new(486,120,87),new(509,87,85));
        shell.Hollow(lining,new(48,176,138,-8),new(63,176,138,-8));
        shell.Form(tint,new(454,113,122,-42),new(489,123,121,-29),new(514,106,109,-19),new(529,68,87,-14));
        shell.Hollow(lining,new(498,88,93),new(522,83,88),new(531,75,79));
        shell.Curve(lining,6,new(0,52,131),new(0,172,127),new(0,283,139),new(0,371,147),new(0,465,104),new(0,521,91));
        shell.Rod(Steel,new(-1,441,111),new(-1,474,104),4);
        foreach(int sign in new[]{-1,1}){
            shell.Curve(lining,7,new(sign*48,199,124),new(sign*101,214,101),new(sign*146,219,63));
            shell.Curve(tape,5,new(sign*25,342,143),new(sign*97,342,122),new(sign*(w-17),342,68));
            shell.Curve(lining,4,new(39*sign,519,83),new(51*sign,474,97),new(61*sign,413,129));
            shell.Dot(Steel,61*sign,411,129,4,9,4);
        }
        kit.Add("Ölzeug",shell.Bake(material));
        var shoulder=new Skin();
        shoulder.Form(tint,new(47,21,28),new(37,53,62),new(7,72,83),new(-43,76,82),new(-107,69,73),
            new(-156,63,65),new(-171,67,66),new(-182,62,66),new(-266,59,58),new(-302,58,59),new(-328,48,51));
        shoulder.Hollow(tape,new(-123,70,73),new(-139,67,72));
        kit.Add("Ölärmel",shoulder.Bake(material));
        var wrist=new Skin();
        wrist.Form(tint,new(25,47,53),new(-12,60,61),new(-36,57,56),new(-48,58,60),new(-93,49,55),
            new(-151,43,47),new(-181,47,48),new(-205,39,42),new(-227,41,43));
        wrist.Form(lining,new(-217,42,45),new(-234,41,44));
        kit.Add("Manschette",wrist.Bake(material));
    }

    readonly MeshInstance3D[] cuffs=new MeshInstance3D[2];
    void Rainwear(bool wet)
    {
        if(wet==weatherproof)return;
        weatherproof=wet;
        ((MeshInstance3D)shirt).Mesh=outfit[wet?"Ölzeug":"Arbeitshemd"];
        for(int i=0;i<2;i++){
            ((MeshInstance3D)sides[i].Sleeve).Mesh=outfit[wet?"Ölärmel":"Ärmel"+i];
            cuffs[i].Visible=wet;
        }
    }

    float effort,headLead,turnRate;
    CartSize? shopping;
    internal void Prepare(Valley v,Agent a,Vector3 direction,float dt,bool paused)
    {
        bool inHall=v.Hall.Indoors(a.At);
        Rainwear(!inHall&&v.F.Weather is "rain" or "snow");
        Stain(a.SoilMarks);
        shopping=inHall&&a==v.Player?v.Cart?.Size:null;
        float desired=0;
        if(shopping is {} kind&&v.Cart is {} purchase){
            var load=Valley.LoadOf(kind,purchase.Lines);
            desired=Math.Min(1,load.Grams/(load.MaxKg*1000f));
        }else if(a.Action=="carry"||loadedUnits>0&&a.Jobs.FirstOrDefault()?.Tool is "load" or "harvest" or "deliver"){
            desired=Math.Min(1,loadedUnits/(barrow?16f:6));
        }else if(a.Jobs.FirstOrDefault()?.Tool is "fill" or "draw_well" or "draw_tank" or "purify" or "store" or "water" or "roots" or "hen_water"){
            desired=.84f*(float)v.S.Water.Can/v.S.Water.LitresPerCan;
        }
        if(paused&&dt>0)return;
        effort=dt==0?desired:Mathf.MoveToward(effort,desired,dt*3);
        float target=Rotation.Y;
        if(Math.Abs(direction.X)+Math.Abs(direction.Z)>.01)target=Mathf.Atan2(direction.X,direction.Z);
        if(dt<=0){Rotation=new(0,target,0);headLead=turnRate=0;return;}
        float delta=Mathf.AngleDifference(Rotation.Y,target);
        float speed=(shopping!=null||barrow?5.1f:7.45f)-effort*.61f;
        turnRate=Mathf.MoveToward(turnRate,Math.Clamp(delta*17,-speed,speed),dt*45);
        float turn=delta*turnRate<0?0:Mathf.Clamp(turnRate*dt,-Math.Abs(delta),Math.Abs(delta));
        Rotation=new(0,Mathf.LerpAngle(Rotation.Y+turn,target,atTap?stepIn:0),0);
        headLead=Mathf.Lerp(headLead,Math.Clamp(delta-turn,-.69f,.69f),1-Mathf.Exp(-dt*14));
    }

    static void GardenTool(Skin tool,string name)
    {
        if(name=="mow"){
            tool.Rod("54736c",new(0,0,0),new(0,1095,0),16);
            tool.Rod("243d40",new(0,855,0),new(0,1021,0),23);
            tool.Rod("b7bdb1",new(0,0,0),new(0,-13,86),33);
            tool.Dot("e49a33",0,-6,119,159,32,96,16);
            tool.Dot("35464a",0,12,93,111,48,69);
            tool.Rod("ecb05a",new(0,786,0),new(103,782,-32),19);
        }else{
            int s=name=="prune"?-1:1;
            {
                tool.Rod("d7793c",new(s*61,-146,-61),new(s*33,2,0),15,11);
                tool.Rod("58696c",new(s*33,2,0),new(-s*9,47,54),9,7);
                tool.Rod("9aaea4",new(-s*9,47,54),new(s*16,87,116),7,3);
            }
            if(s<0){
                tool.Dot(Copper,0,33,42,13,13,13);
                tool.Dot("5c4a39",0,33,54,5,5,4);
            }
        }
    }
    void Tend(string action,float progress,float weight)
    {
        float wave=MathF.Sin(MathF.Tau*progress*2);
        if(action=="mow"){
            var at=new Vector3(.53f*wave*weight,.05f,.846f-.19f*wave*wave);
            at.Y=LocalFloor(at)+.057f+.244f*(1-weight);
            var grip=new Vector3(.073f,1.021f,.313f);
            Hold(implement,action,Upright(grip-at),at);
        }else{
            bool prune=action=="prune";
            var pair=new Vector3(.156f*wave,prune?1.65f+.128f*wave:.264f+.051f*wave,prune?.438f:.611f);
            var work=new Vector3(.131f,.996f,.349f).Lerp(pair,weight);
            var frame=Twist(-wave*.34f)*Pitch(prune?.38f:1.13f);
            var hinge=new Vector3(0,.033f,.042f);
            float opening=.137f*weight*MathF.Sin(6*MathF.Tau*progress);
            for(int sign=-1;sign<=1;sign+=2){
                var turn=frame*Roll(sign*opening);
                Hold(sign<0?implement:accessory,sign<0?"prune":"companion",turn,work+frame*hinge-turn*hinge);
            }
        }
    }
    Vector3 ToolGrip(string action,int side)
    {
        if(action=="mow")return implement.Transform*(side>0?new Vector3(.093f,.782f,-.031f):new Vector3(0,.974f,0));
        return (side<0?implement:accessory).Transform*new Vector3(.047f*side,-.079f,-.032f);
    }
    Vector3 CartContact(CartSize kind,int side,Vector3 hand)
    {
        if(kind==CartSize.Handkorb)return side<0?hand:new Vector3(.39f,.851f,.07f);
        float d=kind==CartSize.Einkaufswagen?.64f:.825f;
        var test=Position+Basis.Z*.665f;
        bool reversed=floor!=null&&!floor.ClearForCart(test);
        return new(side*.205f,.865f,reversed?-.53f+d*.46f+.085f:.58f-d*.46f);
    }
}

public partial class WorldView
{
    internal bool ClearForCart(Vector3 p)=>valley.Map.Free(new(Mathf.FloorToInt(p.X),Mathf.FloorToInt(p.Z)));
}
