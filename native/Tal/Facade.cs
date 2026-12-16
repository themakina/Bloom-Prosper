using Godot;
namespace Tal;

public static partial class Architecture
{
    sealed partial class Builder
    {
        // Petals are small cupped surfaces attached to a common receptacle.
        // A pale edge separates the inflorescence from the leaves in backlight.
        void Blossom(Vector3 centre,float size,Color tint,float turn)
        {
            var n=(Z+Y*(.39f+.31f*MathF.Cos(turn))+X*.43f*MathF.Sin(turn)).Normalized();
            Coneflower(centre,n,size,tint,6+(int)Math.Abs(turn*7)%4,turn);
        }

        void Mouldings(float span,float roof,Color wood,bool shutters)
        {
            float h=roof-.44f;
            Box(0,.368f,.054f,span+.052f,.075f,.119f,stone,Coat.Mineral);
            Box(0,roof-.087f,.063f,span+.22f,.112f,.161f,Tone(wood,.78f));
            Box(0,roof-.022f,.101f,span+.26f,.052f,.186f,Tone(wood,1.12f));
            foreach(int side in new[]{-1,1}){
                float at=(span*.5f-.067f)*side;
                Box(at,.4f+h*.5f,.026f,.105f,h-.109f,.093f,wood);
                Box(at,.453f,.052f,.128f,.109f,.101f,Tone(wood,.75f));
                if(shutters){
                    float x=span*.303f*side;
                    Box(x,2.225f,.08f,1.288f,.087f,.18f,Tone(wood,1.18f));
                    Box(x,2.294f,.054f,1.33f,.063f,.159f,concrete,Coat.Lime);
                    foreach(int dir in new[]{-1,1}){
                        float edge=x+dir*.786f;
                        foreach(float y in new[]{1.106f,2.019f}){
                            Box(edge,y,.124f,.243f,.045f,.027f,iron,Coat.Iron);
                            Turn(new(edge-.093f*dir,y,.135f),new(edge-.093f*dir,y,.156f),.016f,.013f,brass,Coat.Iron,6);
                        }
                    }
                }
            }
            int brackets=(int)(span/.622f);
            for(int j=0;j<brackets;j++){
                float x=span*((j+.5f)/brackets-.5f);
                Beam(new(x,roof-.153f,.03f),new(x,roof-.047f,.341f),.081f,.093f,wood);
            }
        }

        void DoorTrim(Color paint,bool cafe)
        {
            // Raised profiles with a bevel around the timber cassette.
            Color bright=Tone(paint,1.29f);
            foreach(int k in new[]{-1,1}){
                Box(k*.443f,1.207f,.166f,.092f,2.023f,.027f,bright);
                foreach(float y in new[]{.58f,1.87f})Box(k*.496f,y,.174f,.031f,.123f,.036f,iron,Coat.Iron);
            }
            if(!cafe){
                Box(0,.535f,.168f,.779f,.477f,.032f,Tone(paint,.67f));
                Box(0,.535f,.194f,.688f,.371f,.028f,bright);
                for(int k=0;k<4;k++)Box((k-1.5f)*.158f,.535f,.214f,.148f,.314f,.017f,paint);
                for(int i=0;i<3;i++)Box(.109f+i*.087f,1.553f,.169f,.075f,1.235f,.029f,Tone(paint,1+i*.1f));
            }
            Box(0,.235f,.17f,.926f,.073f,.024f,zinc,Coat.Iron);
            Box(0,.182f,.437f,.857f,.02f,.37f,new Color("634533"),Coat.Timber);
            for(int i=-3;i<=3;i++)Box(0,.194f,.44f+i*.042f,.818f,.009f,.014f,new Color("937754"));
            Box(.359f,.829f,.179f,.079f,.096f,.026f,iron,Coat.Iron);
            Turn(new(.359f,.83f,.183f),new(.359f,.83f,.207f),.019f,.019f,brass,Coat.Iron,8);
            // Frosted porch lantern. Its emission follows the household.
            Box(-.775f,2.142f,.064f,.112f,.216f,.122f,iron,Coat.Iron);
            Turn(new(-.775f,2.043f,.158f),new(-.775f,2.221f,.158f),.071f,.062f,new Color("f0d5aa"),Coat.Linen,8);
            Turn(new(-.775f,2.219f,.158f),new(-.775f,2.26f,.158f),.094f,.053f,graphite,Coat.Iron,8);
            Turn(new(-.775f,2.027f,.158f),new(-.775f,2.049f,.158f),.078f,.085f,graphite,Coat.Iron,8);
        }

        // Interlocking clay pantiles. The roll, central channel and lower
        // return share UVs across the whole tile. The distance buffer joins
        // the same drip points with fewer edges, keeping the roof closed.
        void Pantile(Vector3 low,Vector3 high,Vector3 normal,float x,float size,Color clay,bool patina,int row,int piece,Coat shell)
        {
            if(!surfaces.TryGetValue(shell,out var s)){s=new Batch();surfaces.Add(shell,s);}
            bool slate=shell==Coat.Slate;
            var along=(high-low).Normalized();
            float t=MathF.Sin(17.37f*piece+31.71f*row+.71f*x);
            var nose=low-along*(.009f+.004f*t)+normal*(.003f*t);
            var shoulder=high+along*.011f;
            float rise=slate?.010f+.0037f*t:.031f+.0035f*t;
            var tone=Tone(clay,patina?.81f:.92f);
            var uv=new Vector2(piece*.167f+row*.069f,row*.187f+piece*.017f);
            int start=s.position.Count;
            const int count=6;
            for(int j=0;j<count;j++){
                (float u,float v,float slope)=j switch{
                    0=>(.008f,.51f,-.5f),1=>(.13f,1f,0f),2=>(.26f,.58f,.78f),
                    3=>(.41f,.07f,.25f),4=>(.72f,0f,-.06f),_=>(.992f,.41f,-.37f)};
                if(slate){
                    float bevel=j==0||j==count-1?.34f:1;
                    v=bevel+.059f*MathF.Sin(14.4f*u+t*4);
                    slope=j==0?-.44f:j==count-1?.44f:.037f*t;
                }
                var wave=X*(x+u*size)+normal*(v*rise);
                float chip=slate?.005f+.0053f*MathF.Sin(12.81f*j+piece*7.37f+row*4.19f):0;
                var edge=origin+basis*(nose+wave+along*(chip+(slate&&(j==0||j==count-1)?.012f:0)));
                var ridge=origin+basis*(shoulder+wave);
                var n=basis*(normal+X*slope).Normalized();
                var finish=Tone(tone,slate?.82f+.39f*v:.92f+.12f*v);
                // Sample stone within a single shingle. The mesh itself owns
                // the overlapping lower lip and the staggered end joints.
                var a=uv+Vector2.Right*(u*(slate?.024f:.045f));
                s.Add(edge,n,a,finish);
                s.Add(ridge,n,a+Vector2.Down*(slate?.034f:.098f),slate?Tone(clay,.66f):clay);
                s.Add(edge,basis*-along,a,finish);
                s.Add(edge-basis*normal*(.019f+.009f*v),basis*-along,a-Vector2.Down*.007f,Tone(tone,.48f));
            }
            bool forward=X.Cross(along).Dot(normal)<0;
            void Strip(List<int> list,int from,int to){
                int a=start+4*from,b=start+4*to;
                if(!forward)(a,b)=(b,a);
                list.AddRange([a,b,b+1,a,b+1,a+1]);
                list.AddRange([a+2,a+3,b+3,a+2,b+3,b+2]);
            }
            for(int j=0;j<count-1;j++)Strip(s.indices,j,j+1);
            Strip(s.far,0,1);Strip(s.far,1,4);Strip(s.far,4,5);
            // At street distance keep the clay variation, overlap and entire
            // drip edge. The subpixel folds are represented by the normal map.
            Strip(s.silhouette,0,5);
        }

        void Drainage(float a,float eave,float z,float side,Vector3 knee)
        {
            var start=new Vector3(knee.X,.157f,knee.Z);
            var spout=start+Z*side*.173f-Y*.09f;
            Turn(start,spout,.052f,.053f,zinc,Coat.Iron,9,false);
            Turn(spout,spout+Z*(side*.005f),.039f,.039f,shadow,Coat.Iron,9);
            Turn(knee+Y*.039f,knee-Y*.051f,.061f,.052f,graphite,Coat.Iron,8);
            for(float x=.27f-a;x<a-.09f;x+=.847f){
                Box(x,eave-.1f,z-.083f*side,.03f,.128f,.063f,zinc,Coat.Iron);
                Beam(new(x,eave-.158f,z),new(x,eave-.125f,z-.129f*side),.029f,.021f,iron,Coat.Iron);
            }
        }

        void Bench(float x,float end,Color paint)
        {
            // Open slatted top and a row of empty seed trays, kept clear of
            // the live growing area in the centre of the greenhouse.
            for(int i=0;i<7;i++)
                Box(x+(i-3)*.133f,.806f,0,.12f,.056f,2.88f,Vary(oak));
            foreach(int side in new[]{-1,1}){
                Box(x+side*.373f,.747f,0,.061f,.087f,2.882f,paint,Coat.Iron);
                foreach(float z in new[]{-1.211f,1.211f})
                    Box(x+side*.373f,.504f,z,.068f,.472f,.068f,paint,Coat.Iron);
                Beam(new(x+side*.373f,.351f,-1.211f),new(x+side*.373f,.748f,1.211f),.027f,.027f,paint,Coat.Iron);
            }
            for(int j=-1;j<=1;j++){
                var p=new Vector3(x,.841f,j*.57f);
                Box(x,p.Y,p.Z,.612f,.012f,.443f,graphite,Coat.Iron);
                for(int k=-2;k<=2;k++)Box(x+k*.15f,.872f,p.Z,.011f,.069f,.444f,paint,Coat.Iron);
                for(int k=-1;k<=1;k++)Box(x,.872f,p.Z+k*.219f,.612f,.069f,.012f,paint,Coat.Iron);
            }
            for(int j=0;j<3;j++){
                var p=new Vector3(x-.167f+j*.172f,.838f,-1.122f);
                var edge=p+Y*(.13f+.049f*j);
                Turn(p,edge,.054f,.079f,tile,Coat.Lime,9,false);
                Turn(edge-Y*.018f,edge,.085f,.087f,oak,Coat.Lime,9,false);
                Turn(edge-Y*.037f,edge-Y*.035f,.072f,.069f,old,Coat.Lime,9);
            }
            // Ties, gable ventilation and gutter shoe.
            Turn(new(x,1.96f,-end),new(x,1.96f,end),.016f,.016f,zinc,Coat.Iron,6);
            for(int k=0;k<3;k++)
                Box(MathF.Sign(x)*2.371f,2.198f+.076f*k,0,.433f,.033f,.046f,aluminium,Coat.Iron);
        }
    }
}
