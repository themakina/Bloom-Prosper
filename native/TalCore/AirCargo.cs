using Bloom;
using static System.MathF;

namespace Tal;

// The air between the cell centres of the wind map. (X,Z) is the mean motion
// and Gust the strongest push, both as a share of the regional speed. Churn
// is the share of eddies.
public readonly record struct AirStream(float X,float Z,float Gust,float Churn)
{
    public float Rate=>Sqrt(X*X+Z*Z);
}

// Where the air has taken something light. Length is its way over the
// ground, Seconds the time it was under way.
public readonly record struct AirPath(float X,float Z,float Length,float Seconds)
{
    public float Speed=>Seconds>0?Length/Seconds:0;
}

// What the air does with light things at one field. Litter and Dust are what
// lies there to be taken, Path is where ten seconds lead from its centre.
public readonly record struct AirCargo(LocalWind Air,AirPath Path,int Litter,float Dust,float Bloom)
{
    public bool LeavesMove=>Litter>=Valley.LitterSeen&&Air.Gust>=ClimateGrid.LeafGust;
    public bool DustRises=>Dust>0&&Air.Gust>=ClimateGrid.DustGust;
    // The pocket behind a wall keeps what drifts in.
    public bool Trapped=>Air.Character==AirCharacter.Eddy||Path.Length<1&&Air.Shelter>=.35f;
}

public sealed partial class ClimateGrid
{
    // Gusts at the site, as wind at 2 m like every reading of the wind map.
    // Dry leaves leave the ground in a fresh breeze, dry bare soil gives
    // off dust a little later: 4 on the Beaufort scale.
    public const float LeafGust=4.5f,DustGust=5.5f;

    // One reading per cell for the wind asked last. The night and the map
    // walk along the same streamlines many times.
    LocalWind[]? readings;
    bool[]? read;
    Wind readFor;
    internal LocalWind Air(int cell,Wind wind)
    {
        if(readings==null||readFor!=wind){
            readings=new LocalWind[Side*Side];read=new bool[Side*Side];readFor=wind;
        }
        if(!read![cell]){readings[cell]=WindAt(Cell.At(cell),wind);read[cell]=true;}
        return readings[cell];
    }

    // The neighbouring field that the air of this one moves to. Where
    // nothing turns it by more than five degrees, the regional heading
    // holds exactly.
    internal (int X,int Z) Step(int cell,Wind wind)
    {
        var local=Air(cell,wind);
        return local.X*wind.X+local.Z*wind.Z>.996f?((int)Round(wind.X),(int)Round(wind.Z)):
            ((int)Round(local.X),(int)Round(local.Z));
    }

    // No outdoor air: rooms and glasshouses.
    public bool Walled(Cell p)=>p.Inside&&Walled(p.Index);
    bool Walled(int cell)=>dense[cell]>=100&&top[cell]-baseHeight[cell]>.18f;
    // Share of drifting leaves that an obstacle on this cell holds back.
    // Whatever stays below the knee lets them pass.
    internal float Catch(int cell)=>top[cell]-baseHeight[cell]<.3f?0:dense[cell]>=100?1:dense[cell]*.01f;
    internal bool Pool(int cell)=>water[cell]!=0;

    // Linear between the centres of four cells, exactly as a texture of the
    // same readings is filtered. Beyond the valley the regional wind blows.
    // Nothing drifts through a wall: a room has no part in the stream, and
    // towards its walls the motion fades.
    public AirStream Stream(float x,float z,Wind wind)
    {
        if(wind.Speed<=0||float.IsNaN(x)||float.IsNaN(z))return default;
        if(Max(Abs(x),Abs(z))>=Cell.Half)return new(wind.X,wind.Z,wind.Gust/wind.Speed,0);
        if(Blocked(x,z))return default;
        float u=x+Cell.Half-.5f,v=z+Cell.Half-.5f;
        int x0=(int)Floor(u),z0=(int)Floor(v);
        float tx=u-x0,tz=v-z0,sx=0,sz=0,gust=0,churn=0;
        for(int k=0;k<4;k++){
            int cx=Math.Clamp(x0+(k&1),0,Side-1),cz=Math.Clamp(z0+(k>>1),0,Side-1);
            if(Walled(cz*Side+cx))continue;
            float weight=((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz);
            var w=Air(cz*Side+cx,wind);
            float rate=weight*w.Speed/wind.Speed;
            sx+=rate*w.X;sz+=rate*w.Z;gust+=weight*w.Gust/wind.Speed;churn+=weight*w.Turbulence;
        }
        return new(sx,sz,gust,churn);
    }
    // Inside a room or a glasshouse.
    public bool Blocked(float x,float z)
        =>Max(Abs(x),Abs(z))<Cell.Half&&Walled(((int)Floor(z)+Cell.Half)*Side+(int)Floor(x)+Cell.Half);

    // Something light released at (x,z) follows the mean motion. One step
    // per metre that the open wind travels, each taken with the air found
    // half a step ahead. A steady stream keeps its lines at every speed, so
    // the path only depends on the stretch the wind has covered. No step
    // ends inside a wall: what meets one slides along it or stays in front.
    public const float DriftLimit=400;
    public AirPath Drift(float x,float z,Wind wind,float seconds,List<(float X,float Z)>? trail=null)
    {
        if(float.IsNaN(seconds)||seconds<0||wind.Speed*seconds>DriftLimit)throw new ArgumentOutOfRangeException(nameof(seconds));
        float metres=wind.Speed*seconds,length=0;
        trail?.Add((x,z));
        for(int done=0;done<metres;done++){
            float step=Min(1,metres-done);
            var a=Stream(x,z,wind);
            float mx=x+.5f*step*a.X,mz=z+.5f*step*a.Z;
            var b=Blocked(mx,mz)?a:Stream(mx,mz,wind);
            float nx=x+step*b.X,nz=z+step*b.Z;
            if(Blocked(nx,nz)){
                if(!Blocked(nx,z))nz=z;
                else if(!Blocked(x,nz))nx=x;
                else{nx=x;nz=z;}
            }
            length+=Sqrt((nx-x)*(nx-x)+(nz-z)*(nz-z));
            x=nx;z=nz;
            trail?.Add((x,z));
        }
        return new(x,z,length,seconds);
    }
}

public sealed partial class Valley
{
    // From this much litter on a square metre leaves are seen lying about.
    public const int LitterSeen=8;

    // Rain, snow, mist and snow on the ground bind all dust.
    internal bool DustWeather=>F.Weather is not ("rain" or "snow" or "mist")&&SnowCover<=0;

    // How dry open ground is at its place: wet from 80 % moisture, as dry as
    // it gets at 20 %. In the sun and wind it dries a day or two before the
    // ground in a hollow, in the shade or behind a wall.
    static float DryShare(int moisture)=>Math.Clamp((80-moisture)/60f,0,1);
    public float DrynessAt(Cell p)=>GroundMoisture(p) is int m?DryShare(m):0;

    // Bare ground only. Gravel paths wear open under feet and wheels, a
    // trodden meadow shows its soil, a bed gives dust while its own soil is
    // dry and the crop has not closed over it. Paving, roofs and water none.
    float BareGround(Site? site,Cell p)
    {
        if(site==null)return Math.Clamp((FloraAt(p).Tracks-40)/160f,0,1);
        if(site.Kind=="path")return site.Pavers?0:.45f+.55f*FloraAt(p).Tracks/255f;
        if(site.Kind!="bed"||F.Find(site.Id) is not {} bed)return 0;
        float open=bed.Crop==""||bed.Age==0?1:bed.Age*2<bed.Definition.Days?.7f:.25f;
        return open*Math.Clamp((40-Game.Moisture(bed))/30f,0,1);
    }
    // A bed answers with its own soil, other ground with how dry it is at
    // its place.
    public float DustAt(Cell p)
    {
        if(!p.Inside||!DustWeather)return 0;
        var site=At(p);
        float bare=BareGround(site,p);
        return bare<=0?0:site?.Kind=="bed"?bare:bare*DrynessAt(p);
    }
    // The whole valley at once, 255 for the dustiest ground: DustAt of
    // every field in one pass.
    public byte[] DustSources()
    {
        var dust=new byte[Cell.Count];
        if(!DustWeather)return dust;
        var grid=Climate;
        float Dry(Cell c){float rate=grid.Drying(c);return float.IsNaN(rate)?0:DryShare(OpenMoisture(rate));}
        static byte Share(float dust)=>(byte)Round(255*dust);
        if(Diary.Nature?.Land is {} land)
            for(int i=0;i<dust.Length;i++)
                if(land.Tracks[i]>40)dust[i]=Share(Math.Clamp((land.Tracks[i]-40)/160f,0,1)*Dry(Cell.At(i)));
        // Backwards, so that a field shared by two angled sites belongs to
        // the one that At() finds.
        for(int n=S.Sites.Count-1;n>=0;n--){
            var site=S.Sites[n];
            bool open=site.Kind is "path" or "bed";
            foreach(var c in site.Cells()){
                if(!c.Inside)continue;
                float bare=open?BareGround(site,c):0;
                dust[c.Index]=bare<=0?(byte)0:Share(site.Kind=="bed"?bare:bare*Dry(c));
            }
        }
        return dust;
    }

    // Reading for the wind map: the air of this field, where it leads within
    // ten seconds and what it finds to take along.
    public AirCargo CargoAt(Cell p,Wind wind)
    {
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));
        var grid=Climate;
        var ground=FloraAt(p);
        var site=At(p);
        bool open=site==null||!site.Solid;
        return new(grid.Air(p.Index,wind),grid.Drift(p.X+.5f,p.Z+.5f,wind,10),
            open?ground.Litter:0,DustAt(p),site==null?ground.Bloom:0);
    }

    // Fallen leaves and clippings travel with the air of each place. A gust
    // above the threshold lifts a share of what lies on a field and carries
    // it along the local stream, the further the stronger it blows. Where
    // the air lets go, in a lee or in the pocket behind a house, they come
    // to rest and turn into humus there. A wall stops them at its foot.
    // Hedges, fences and standing crops drop the share they screen in front
    // of them. Paving and beds are swept clean on the way. Leaves that
    // reach water or leave the own land are gone.
    internal int LeafDrift(Wind flow,int strength,bool wet)
    {
        if(Diary.Nature?.Land is not {} land||strength<=0||flow.Speed<=0)return 0;
        // Nothing comes to rest on a building, a bed, paving or in a doorway.
        var taken=new bool[Cell.Count];
        foreach(var site in S.Sites){
            if(site.Kind!="path"||site.Pavers)foreach(var c in site.Cells())if(c.Inside)taken[c.Index]=true;
            if(site.Entrance&&site.Door.Inside)taken[site.Door.Index]=true;
        }
        var owned=new bool[Cell.Count];
        var own=new List<int>();
        foreach(var plot in S.Land){
            if(plot.Owner!=0)continue;
            int left=plot.Key.X*24-12,north=plot.Key.Z*24-12;
            for(int z=north;z<north+24;z++)for(int x=left;x<left+24;x++){
                int i=new Cell(x,z).Index;
                owned[i]=true;
                if(!taken[i]&&land.Litter[i]!=0)own.Add(i);
            }
        }
        if(own.Count==0)return 0;
        var grid=Climate;
        float Lift(int i)=>Math.Clamp((grid.Air(i,flow).Gust-ClimateGrid.LeafGust)/ClimateGrid.LeafGust,0,1);
        float share=Min(.9f,.3f*strength)*(wet?.4f:1);
        var before=(byte[])land.Litter.Clone();
        int moved=0;
        foreach(int i in own){
            float lift=Lift(i);
            int load=(int)(before[i]*lift*share);
            if(load==0)continue;
            void Drop(int cell,int amount){
                int room=cell==i?0:Math.Min(amount,255-land.Litter[cell]);
                land.Litter[cell]=(byte)(land.Litter[cell]+room);land.Litter[i]=(byte)(land.Litter[i]-room);
                moved+=room;
            }
            var at=Cell.At(i);
            int rest=i,reach=3+(int)(9*lift);
            bool gone=false;
            for(int leg=0;leg<reach&&load>0;leg++){
                var (dx,dz)=grid.Step(at.Index,flow);
                var next=at.Offset(dx,dz);
                if(!next.Inside||!owned[next.Index]||grid.Pool(next.Index)){gone=true;break;}
                int j=next.Index;
                float held=grid.Catch(j);
                if(held>=1)break;
                int kept=(int)(load*held);
                Drop(rest,kept);load-=kept;
                at=next;
                if(!taken[j])rest=j;
                if(Lift(j)<=0)break;
            }
            if(gone){land.Litter[i]=(byte)(land.Litter[i]-load);moved+=load;}
            else Drop(rest,load);
        }
        return moved;
    }
}
