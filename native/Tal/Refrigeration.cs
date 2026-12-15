using Godot;
namespace Tal;

public static partial class Architecture
{
    // One air unit and one array per building, regardless of the bay count.
    // Baking them in the shell keeps clipping, occlusion and picking aligned.
    sealed partial class Builder
    {
        public void Refrigeration(int bays,int rows,bool solar){
            float end=(rows*3-.72f)*.5f;
            float left=-(bays-1)*2;
            Face(left,end);
            Box(0,2.407f,.254f,2.486f,.183f,.033f,new("153b3e"),Coat.Iron);
            Box(-1.178f,2.407f,.274f,.077f,.168f,.023f,new("5cc1c6"),Coat.Iron);
            Face(bays*2-.34f,0,1);
            foreach(float x in new[]{-.473f,.473f}){
                Box(x,.32f,.187f,.125f,.345f,.235f,graphite,Coat.Iron);
                Box(x,.401f,.165f,.159f,.067f,.298f,aluminium,Coat.Iron);
            }
            Box(0,.761f,.185f,1.246f,.679f,.249f,new("d1dcd5"),Coat.Iron);
            Box(0,1.105f,.183f,1.275f,.044f,.274f,aluminium,Coat.Iron);
            Box(.304f,.767f,.307f,.488f,.516f,.024f,graphite,Coat.Iron);
            for(int i=0;i<12;i++)
                Box(.305f,.538f+i*.042f,.32f,.468f,.019f,.027f,new("657985"),Coat.Iron);
            Turn(new(-.289f,.761f,.307f),new(-.289f,.761f,.315f),.282f,.282f,shadow,Coat.Iron,32);
            for(int i=-5;i<=5;i++){
                float h=.528f*Mathf.Sqrt(1-i*i*.0324f);
                Box(-.289f+i*.047f,.761f,.351f,.008f,h,.009f,graphite,Coat.Iron);
            }
            Turn(new(-.59f,.534f,.189f),new(-.91f,.534f,.189f),.021f,.021f,brass);
            Turn(new(-.91f,.534f,.189f),new(-.91f,.534f,0),.021f,.021f,brass);
            Face();
            if(!solar)return;
            const float slope=.09f;
            Vector3 axis=Z+Y*slope,normal=(Y-Z*slope).Normalized();
            var centre=X*left+Y*(2.69f+end*slope)+normal*.197f;
            foreach(int s in new[]{-1,1})
                Prism(centre+axis*(s*.63f)-normal*.056f,X*1.624f,normal*.044f,axis*.034f,graphite,Coat.Iron);
            for(int i=-1;i<=1;i++){
                var p=centre+X*(i*1.10f);
                Prism(p,X*.541f,normal*.033f,axis*.937f,aluminium,Coat.Iron);
                Prism(p+normal*.037f,X*.522f,normal*.006f,axis*.918f,new("0f233e"),Coat.Iron);
                for(int r=0;r<10;r++)
                    for(int t=0;t<6;t++){
                        var c=p+axis*((r-4.5f)*.181f)+X*((t-2.5f)*.172f)+normal*.045f;
                        var right=X*.0826f;var up=axis*.0875f;
                        Panel(Coat.Iron,Vary(new("253d61"),.14f),normal,c-right-up,c+right-up,c+right+up,c-right+up);
                    }
                Prism(p+normal*.047f,X*.522f,normal*.002f,axis*.005f,aluminium,Coat.Iron);
            }
        }
        public void Rotor(){
            for(int i=0;i<6;i++){
                Vector3 spoke=X.Rotated(Z,i*Mathf.Tau/6),edge=spoke.Cross(Z);
                Prism(spoke*.146f,spoke*.114f,edge*.036f+Z*.009f,Z*.003f,new("a6c1bd"),Coat.Iron);
            }
            Turn(-Z*.01f,Z*.014f,.067f,.064f,aluminium,Coat.Iron,16);
        }
    }

    public static MeshInstance3D Fan(Node3D shell,Site site){
        if(!cache.TryGetValue(("rotor",0),out var mesh)){
            var b=new Builder();b.Rotor();cache[("rotor",0)]=mesh=b.Finish();
        }
        var rotor=new MeshInstance3D{Name="Rotor",Position=new(site.Bays*2-.009f,.761f,.289f),
            Rotation=new(0,Mathf.Pi/2,0),Mesh=mesh,VisibilityRangeEnd=37};
        shell.AddChild(rotor);
        Sign(shell,"K Ü H L L A G E R    ·    "+site.Id,new(2-2*site.Bays,2.406f,site.Depth*.5f-.079f),.142f,new("d6fbf3"));
        return rotor;
    }
}
