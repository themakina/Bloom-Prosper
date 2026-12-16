using Bloom;
using static System.MathF;

namespace Tal;

// Speed and Gust refer to the site exposure of low plants, expressed as wind
// at 2 m over open ground. (X,Z) is the local heading of the mean flow.
// Gain is the share of the regional stream that the detour around obstacles
// and the terrain leave here: above 1 in gaps and on crests, below 1 where
// air piles up in front of a wall. Turbulence is the share of eddies.
public readonly record struct LocalWind(float Speed,float Gust,float Shelter,
    float X=0,float Z=0,float Gain=1,float Turbulence=0)
{
    public int FromDegrees=>((int)Round(Atan2(-X,Z)*180/PI)+360)%360;
    public string FromCompass=>Wind.Compass(FromDegrees);
    // Signed turn of the local flow against the regional wind, clockwise on the map.
    public int Deflection(Wind regional)=>(int)Round(Atan2(regional.X*Z-regional.Z*X,regional.X*X+regional.Z*Z)*180/PI);
    // A stall is calm without an obstacle upwind: the wall ahead holds the air back.
    public AirCharacter Character=>Turbulence>=.5f&&Shelter>=.2f?AirCharacter.Eddy:
        Gain>=1.12f&&Shelter<.05f?AirCharacter.Jet:
        Shelter>=.35f?(Gain<=.75f&&Shelter+.8f*Gain<1?AirCharacter.Stall:AirCharacter.Lee):
        Turbulence>=.5f?AirCharacter.Gusty:AirCharacter.Open;
}

public enum AirCharacter { Open, Lee, Eddy, Jet, Gusty, Stall }

// Near-ground air cannot pass through a building. It is displaced sideways,
// squeezed through gaps and stalls in front of walls. Where it piles up, a
// share escapes over the roofs, so a detour stays a matter of a few metres
// and the open field keeps the regional wind. Two solutions of the same mass
// balance, one for flow along +X and one along +Z, are sufficient: any other
// heading is their linear combination. Only additions, multiplications and
// divisions in a fixed order, so every platform and every reload reproduces
// the identical field.
internal sealed class FlowField
{
    const int Side=Cell.Side,Pad=12,N=Side+2*Pad,Row=N+2;
    // Tight is the share that still seeps through a full wall. Escape is the
    // vertical exchange per cell: disturbances fade over about four metres.
    // 28 passes leave less than 0.0001 of the regional speed against 4000.
    const float Tight=.04f,Escape=.0625f,Relax=1.7f;
    const int Sweeps=28;
    readonly byte[] key;
    // Response of the local flow to a unit wind along +X (xx,zx) and +Z (xz,zz).
    readonly float[] xx=new float[Cell.Count],zx=new float[Cell.Count],xz=new float[Cell.Count],zz=new float[Cell.Count];
    internal bool Matches(byte[] blocking)=>key.AsSpan().SequenceEqual(blocking);
    internal static int Solved {get;private set;}

    // The field is a pure function of the obstacles. A reload, a second
    // valley with the same village or a returning season reuse the result.
    static readonly List<FlowField> recent=[];
    internal static FlowField For(byte[] blocking)
    {
        lock(recent){
            int at=recent.FindIndex(f=>f.Matches(blocking));
            var field=at<0?new FlowField(blocking):recent[at];
            if(at>=0)recent.RemoveAt(at);
            else if(recent.Count==6)recent.RemoveAt(5);
            recent.Insert(0,field);
            return field;
        }
    }

    FlowField(byte[] blocking)
    {
        key=(byte[])blocking.Clone();
        Solved++;
        if(Array.TrueForAll(key,k=>k==0)){
            Array.Fill(xx,1f);Array.Fill(zz,1f);
            return;
        }
        // A rim of open cells around the padded square removes every edge case.
        var open=new float[Row*Row];
        Array.Fill(open,1f);
        for(int i=0;i<Cell.Count;i++)open[(i/Side+Pad+1)*Row+i%Side+Pad+1]=1-key[i]*(1-Tight)/15f;
        // Conductance of the faces towards +X and +Z and the inverse diagonal.
        var east=new float[Row*Row];var south=new float[Row*Row];var inverse=new float[Row*Row];
        for(int c=0;c<Row*Row-Row;c++){
            float a=open[c],b=open[c+1],d=open[c+Row];
            east[c]=2*a*b/(a+b);
            south[c]=2*a*d/(a+d);
        }
        for(int z=1;z<=N;z++)for(int c=z*Row+1;c<=z*Row+N;c++)
            inverse[c]=1/(east[c]+east[c-1]+south[c]+south[c-Row]+Escape);
        Read(Solve(east,south,inverse,true),east,south,true,xx,zx);
        Read(Solve(east,south,inverse,false),east,south,false,xz,zz);
    }

    // The unknown is the deviation from a uniform potential. It vanishes at
    // the rim, so the far field stays the regional wind.
    static float[] Solve(float[] east,float[] south,float[] inverse,bool x)
    {
        var p=new float[Row*Row];var source=new float[Row*Row];
        for(int z=1;z<=N;z++)for(int c=z*Row+1;c<=z*Row+N;c++)
            source[c]=x?east[c]-east[c-1]:south[c]-south[c-Row];
        // Two colours: no update waits for its neighbour in the same pass.
        for(int sweep=0;sweep<2*Sweeps;sweep++){
            for(int z=1;z<=N;z++){
                int c=z*Row+1+(z+sweep)%2;
                for(int end=z*Row+N;c<=end;c+=2){
                    float sum=source[c]+east[c]*p[c+1]+east[c-1]*p[c-1]+south[c]*p[c+Row]+south[c-Row]*p[c-Row];
                    p[c]+=Relax*(sum*inverse[c]-p[c]);
                }
            }
        }
        return p;
    }

    void Read(float[] p,float[] east,float[] south,bool x,float[] u,float[] v)
    {
        float slopeX=x?1:0,slopeZ=x?0:1;
        for(int i=0;i<Cell.Count;i++){
            int c=(i/Side+Pad+1)*Row+i%Side+Pad+1;
            float here=p[c];
            float qe=east[c]*(slopeX+p[c+1]-here),qw=east[c-1]*(slopeX+here-p[c-1]);
            float qs=south[c]*(slopeZ+p[c+Row]-here),qn=south[c-Row]*(slopeZ+here-p[c-Row]);
            u[i]=.5f*(qe+qw);v[i]=.5f*(qs+qn);
        }
    }

    internal (float X,float Z) Along(int cell,float x,float z)=>(xx[cell]*x+xz[cell]*z,zx[cell]*x+zz[cell]*z);
}

public sealed partial class ClimateGrid
{
    // Share of an obstacle's face that stops air, in percent. Slatted and
    // leafy structures bleed. They calm the air behind them without a vortex.
    readonly byte[] dense=new byte[Side*Side];
    internal static byte Density(string kind)=>kind switch{
        "house" or "inn" or "hut" or "shed" or "kitchen" or "glass"=>100,
        "coop"=>90,"market"=>70,"stand"=>60,"well"=>80,"pump"=>70,
        "border"=>60,"fence"=>45,"pot"=>50,"yard"=>40,"terrace"=>25,
        _=>0
    };
    const byte Brush=50,Crop=50;
    float Screen(int i)=>dense[i] is 0 or >=100?1:.3f+.007f*dense[i];

    // Air passes below a crown, so trees are kept apart from the columns
    // that cast shade. Heights are absolute, the clear trunk is relative.
    readonly float[] crownTop=new float[Side*Side],crownClear=new float[Side*Side];
    readonly int[] crownOf=new int[Side*Side];
    float foliage=1;
    bool Trunk(int i)=>crownOf[i]!=0&&crownOf[i]==owner[i];

    void Crowns(Valley v)
    {
        // Bare branches in winter.
        foliage=v.F.Season==3?.4f:1;
        foreach(var site in v.S.Sites){
            if(site.Kind is not ("wood" or "apple")||!site.At.Inside)continue;
            int trunk=site.At.Index;
            if(owner[trunk]!=site.Id)continue;
            float height=top[trunk]-baseHeight[trunk];
            float reach=site.Kind=="wood"?2.3f:height>=4?1.6f:height>=2.9f?1.1f:.5f;
            float clear=site.Kind=="wood"?1.9f:.34f*height;
            int r=(int)reach;
            for(int dz=-r;dz<=r;dz++)for(int dx=-r;dx<=r;dx++){
                float d=dx*dx+dz*dz;
                var q=site.At.Offset(dx,dz);
                if(d>reach*reach||!q.Inside)continue;
                int i=q.Index;
                // The crown thins out towards its rim.
                float crest=baseHeight[trunk]+height*(1-.22f*d/(reach*reach));
                if(crownOf[i]!=0&&crest<=crownTop[i])continue;
                crownTop[i]=crest;crownClear[i]=baseHeight[trunk]+clear;crownOf[i]=site.Id;
            }
        }
    }

    // A wake reaches fourteen cells and runs out smoothly over the last three.
    const int Reach=14;
    static float Fade(int step)=>(1-.04f*step)*Min(1,(Reach+1-step)*.25f);

    // Only the part of an obstacle above the sampled level slows the air.
    public float Shelter(Cell p,Wind wind,int ignore=0,float level=.18f)
    {
        if(!p.Inside)return 0;
        float low=baseHeight[p.Index],shield=0;
        for(int step=1;step<=Reach;step++){
            var q=p.Offset(-(int)Round(wind.X*step),-(int)Round(wind.Z*step));
            if(!q.Inside)break;
            int i=q.Index;
            float fade=Fade(step);
            if(!Trunk(i)){
                float h=(owner[i]==ignore?baseHeight[i]:top[i])-low;
                shield=Max(shield,Screen(i)*(h-level)/(h>0?h+step*.5f:.5f)*fade);
            }
            if(crownOf[i]!=0&&crownOf[i]!=ignore){
                float h=crownTop[i]-low;
                float share=(low+level<crownClear[i]?.3f:.62f)*foliage;
                if(h>level)shield=Max(shield,share*(h-level)/(h+step*.5f)*fade);
            }
        }
        return Math.Clamp(shield,0,.91f);
    }

    byte[]? blocking;
    FlowField? flow;
    FlowField Flow=>flow??=farm.Airfield(blocking??=Blocking());

    // Sixteen classes keep the key stable while trees and brush grow slowly.
    // Air also climbs over a low roof: only a full storey closes the way.
    // Crops stay permeable: they shelter their lee but do not divert the flow.
    const float Storey=3.5f;
    byte[] Blocking()
    {
        var levels=new byte[Side*Side];
        for(int i=0;i<levels.Length;i++){
            if(Trunk(i)){levels[i]=(byte)(foliage<1?2:4);continue;}
            if(dense[i]!=0&&dense[i]!=Crop){
                float rise=Math.Clamp((top[i]-baseHeight[i])/Storey,0,1);
                levels[i]=(byte)Round(rise*dense[i]*.15f);
            }
            if(levels[i]==0&&crownOf[i]!=0)levels[i]=(byte)(foliage<1?1:2);
        }
        return levels;
    }

    // Logarithmic profile over short grass, 1 at the reference height of 2 m.
    const float Roughness=.03f;
    public const float Reference=2;
    public static float Profile(float metres)=>
        MathF.Round((float)(Math.Log(Math.Max(metres,.06)/Roughness)/Math.Log(Reference/Roughness))*10000)/10000;

    // Earthworks: a crest stands in faster air, a hollow in slower air.
    float Exposure(Cell p)
    {
        if(relief==null)return 1;
        float sum=0;
        int count=0;
        for(int z=-4;z<=4;z++)for(int x=-4;x<=4;x++){
            var q=p.Offset(x,z);
            if(!q.Inside)continue;
            sum+=baseHeight[q.Index];count++;
        }
        return 1+Math.Clamp(.07f*(baseHeight[p.Index]-sum/count),-.18f,.25f);
    }

    // One march against the regional wind. Churn peaks where the separated
    // flow meets the ground again. Eddy marks the reversed core at a wall.
    (float Churn,float Eddy) Wake(Cell p,Wind wind,int ignore,float level)
    {
        float low=baseHeight[p.Index],churn=0,eddy=0;
        int sideX=-(int)Round(wind.Z),sideZ=(int)Round(wind.X);
        for(int lane=-1;lane<=1;lane++){
            float weight=lane==0?1:.6f;
            for(int step=1;step<=Reach;step++){
                var q=p.Offset(lane*sideX-(int)Round(wind.X*step),lane*sideZ-(int)Round(wind.Z*step));
                if(!q.Inside)break;
                int i=q.Index;
                bool own=ignore!=0&&owner[i]==ignore;
                float rise=Trunk(i)?0:(own?baseHeight[i]:top[i])-low-level;
                float solid=own||dense[i]==0?.6f:dense[i]*.01f;
                if(crownOf[i]!=0&&crownOf[i]!=ignore&&low+level>=crownClear[i]&&crownTop[i]-low-level>rise){
                    rise=crownTop[i]-low-level;solid=.35f*foliage;
                }
                if(rise<.4f)continue;
                float reach=step/rise;
                float shape=reach<1.5f?.6f+.267f*reach:Max(0,1-(reach-1.5f)/4.5f);
                churn=Max(churn,weight*solid*Min(1,rise/2.5f)*shape*Min(1,(Reach+1-step)*.2f));
                if(lane==0&&rise>=1)eddy=Max(eddy,solid*solid*Math.Clamp(1.6f-reach,0,1));
            }
        }
        return (churn,eddy);
    }

    // Leaving out an object also leaves out the detour it forces on the air.
    (float X,float Z) Ambient(Cell p,Wind wind,int ignore)
    {
        var field=Flow;
        if(ignore!=0){
            for(int dz=-2;dz<=2;dz++)for(int dx=-2;dx<=2;dx++){
                var q=p.Offset(dx,dz);
                if(q.Inside&&owner[q.Index]==ignore&&blocking![q.Index]!=0)return (wind.X,wind.Z);
            }
        }
        return field.Along(p.Index,wind.X,wind.Z);
    }

    const float GlassShelter=.95f;
    // The detour around walls belongs to the air near the ground. Above the
    // highest roof of the village the regional wind passes undisturbed.
    const float Ceiling=7;

    // height = 0 reports the site exposure. A positive height samples the air
    // at that level above the ground: faster aloft, and only obstacles that
    // reach above the level provide shelter.
    public LocalWind WindAt(Cell p,Wind wind,int ignore=0,bool glass=false,float height=0)
    {
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));
        if(height<0||float.IsNaN(height))throw new ArgumentOutOfRangeException(nameof(height));
        if(glass)return new(wind.Speed*(1-GlassShelter),wind.Gust*(1-GlassShelter),GlassShelter,wind.X,wind.Z);
        float level=height>0?height:.18f,rate=height>0?Profile(height):1;
        // Within walls the air stands as still as under glass. Above the
        // roof it moves freely.
        int here=p.Index;
        bool walls=dense[here]>=100&&owner[here]!=ignore;
        if(walls&&top[here]-baseHeight[here]>level)
            return new(wind.Speed*(1-GlassShelter),wind.Gust*(1-GlassShelter),GlassShelter,wind.X,wind.Z);
        float shield=Shelter(p,wind,ignore,level);
        var (churn,eddy)=Wake(p,wind,ignore,level);
        var (ax,az)=walls?(wind.X,wind.Z):Ambient(p,wind,ignore);
        if(height>Reference){
            float near=Math.Clamp((Ceiling-height)/(Ceiling-Reference),0,1);
            ax=wind.X+(ax-wind.X)*near;az=wind.Z+(az-wind.Z)*near;
        }
        // Even the narrowest slot between long walls stays below 1.75.
        float pace=Sqrt(ax*ax+az*az);
        if(pace>1.3f){
            float capped=1.3f+(pace-1.3f)/(1+(pace-1.3f)/.45f);
            ax*=capped/pace;az*=capped/pace;pace=capped;
        }
        float lift=Exposure(p);
        // The reversed core replaces the forward flow close to a wall.
        float forward=(1-shield)*(1-eddy),back=.3f*eddy*shield;
        float x=ax*forward-back*wind.X,z=az*forward-back*wind.Z;
        float mean=Sqrt(x*x+z*z);
        float ratio=mean*lift;
        churn=Min(1,churn+.5f*Math.Clamp((pace-1.12f)/.4f,0,1));
        float speed=wind.Speed*ratio*rate;
        float burst=((wind.Gust-wind.Speed)*(1-.55f*shield)+.35f*churn*shield*wind.Speed)
            *Max(pace,.15f*shield)*lift*rate;
        if(mean<.0001f){x=wind.X;z=wind.Z;mean=1;}
        return new(speed,speed+Max(0,burst),Math.Clamp(1-ratio,0,GlassShelter),x/mean,z/mean,pace*lift,churn);
    }

    // Share of the regional flow that crosses this cell near the ground,
    // before wake and shelter. Over a full row across the wind it averages 1.
    internal float Passage(Cell p,Wind wind)
    {
        var (x,z)=Flow.Along(p.Index,wind.X,wind.Z);
        return x*wind.X+z*wind.Z;
    }
}

public sealed partial class Valley
{
    FlowField? airfield;
    internal FlowField Airfield(byte[] blocking)=>airfield!=null&&airfield.Matches(blocking)?airfield:airfield=FlowField.For(blocking);
}
