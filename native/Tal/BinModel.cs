using Godot;
namespace Tal;
public static partial class Architecture
{
    public static void AddComposter(Node3D house,CompostBin bin){
        int state=bin.Ready?2:bin.Running?1:0;
        if(!cache.TryGetValue(("bin",state),out var mesh)){
            var b=new Builder();b.Composter(state);cache[("bin",state)]=mesh=b.Finish();
        }
        // Inside the existing 6 × 5 m footprint, leaving door and approach free.
        house.AddChild(new MeshInstance3D{Name="Komposter",Mesh=mesh,Position=new(-2.19f,.01f,2.156f)});
    }
    sealed partial class Builder
    {
        public void Composter(int state){
            Box(0,.421f,0,.895f,.804f,.544f,graphite,Coat.Iron);
            for(int i=0;i<4;i++){
                bool front=i%2==0;
                Face(front?0:i==1?.447f:-.447f,front?i==0?.272f:-.272f:0,i);
                for(int k=0;k<8;k++)Box(0,.096f+.093f*k,.016f,front?.902f:.541f,.073f,.037f,Vary(new("8c684b")));
                for(int j=-1;j<=1;j+=2)Box(j*(front?.439f:.266f),.408f,.036f,.046f,.802f,.049f,graphite,Coat.Iron);
            }
            Face();
            Box(0,.843f,0,.975f,.067f,.654f,new("305543"),Coat.Iron);
            Box(0,.883f,0,.894f,.016f,.567f,new("42624c"),Coat.Iron);
            for(int i=-3;i<=3;i++)Box(i*.117f,.902f,0,.022f,.026f,.521f,graphite,Coat.Iron);
            Box(.045f,.281f,.322f,.519f,.322f,.038f,graphite,Coat.Iron);
            Box(.045f,.354f,.37f,.207f,.035f,.075f,aluminium,Coat.Iron);
            Box(0,.642f,.311f,.17f,.122f,.029f,state==2?new("87bb60"):state==1?brass:aluminium,Coat.Iron);
        }
    }
}
