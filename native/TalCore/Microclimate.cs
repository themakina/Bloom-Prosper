using Bloom;
using static System.MathF;

namespace Tal;

// The game uses a compressed calendar at 51° north. All directions are in
// world space (+X east, +Z south), independent of the camera and quality level.
public readonly record struct SunPosition(float Year,float Height,float Azimuth,float Hours)
{
    public static SunPosition At(int season,int date,int length,float hour)
    {
        float year=(season+(date-1f+hour/24)/Max(1,length))*.25f;
        const float lat=51*PI/180;
        float dec=.4091f*Sin(Tau*year),meridian=(hour-12.05f)*PI/12;
        float height=Sin(lat)*Sin(dec)+Cos(lat)*Cos(dec)*Cos(meridian);
        float azimuth=Atan2(-Sin(meridian),Sin(lat)*Cos(meridian)-Cos(lat)*Tan(dec));
        return new(year,height,azimuth,24/PI*Acos(Math.Clamp(-Tan(lat)*Tan(dec),-1,1)));
    }
}

public readonly record struct Wind(float X,float Z,float Speed,float Gust)
{
    // Stable integer mixing avoids changing the farm's weather random stream.
    public static float Noise(uint seed,int x,int z,int day=0)
    {
        unchecked{
            uint h=seed^((uint)x*0x9e3779b9u)^((uint)z*0x8da6b343u)^((uint)day*0x6c8e9cf5u);
            h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;h^=h>>16;
            return (h>>8)*(1f/16777216);
        }
    }

    public static Wind At(uint seed,int day,string weather,float hour)
    {
        float time=day+hour/24f;
        float phase=Noise(seed,7,19)*Tau;
        float angle=1.1f+phase+.97f*Sin(.71f*time+phase)+.38f*Sin(time*4.83f)+.19f*Sin(time*12.73f-phase);
        float baseSpeed=weather switch{"rain"=>7.9f,"snow"=>5.7f,"mist"=>.91f,"cloud"=>4.32f,_=>2.54f};
        float speed=baseSpeed*(.57f+.64f*Noise(seed,2,7,day)+.17f*Sin(time*11+phase)+.071f*Sin(time*28.1f));
        return new(Cos(angle),Sin(angle),speed,speed*(1.22f+.65f*Noise(seed,day,3)));
    }

    // Air travels along (X,Z). The compass names its origin, clockwise from north.
    public int FromDegrees=>((int)Round(Atan2(-X,Z)*180/PI)+360)%360;
    public string FromCompass=>((FromDegrees+22)/45%8) switch{
        0=>"N",1=>"NO",2=>"O",3=>"SO",4=>"S",5=>"SW",6=>"W",_=>"NW"};

    public int Sector=>((int)Round(Atan2(Z,X)*8/PI)+16)%16;
    public static Wind InSector(int sector)=>new(Cos(sector*PI/8),Sin(sector*PI/8),1,1);
}

public readonly record struct LocalWind(float Speed,float Gust,float Shelter);

public enum SoilKind { Lehm, Sand, Humus, Ton }

public readonly record struct LocalClimate(float SunHours,float DayLength,float Temperature,float GroundTemperature,
    float Humidity,float Evaporation,float Breeze,float Gust,float Shelter,float Slope,
    bool Glass,SoilKind Ground,float Shade,float Rain,float Height,float ToLightX,float ToLightZ)
{
    public string SoilName=>Ground switch{SoilKind.Sand=>"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"};
}

// The scene, the field inspector and the daily simulation sample one and the
// same obstacle grid. Only the small footprint around a parcel is inspected.
public sealed class ClimateGrid
{
    const int Side=72;
    readonly float[] baseHeight=new float[Side*Side],top=new float[Side*Side];
    readonly byte[] water=new byte[Side*Side],sealedGround=new byte[Side*Side];
    readonly int[] owner=new int[Side*Side];
    readonly Valley farm;
    readonly int day;
    readonly WayMap map;
    readonly Relief? relief;
    internal bool OpenGround(Cell p)=>owner[p.Index]<=0;
    internal bool Current(Valley v)=>map==v.Map&&day==v.F.Day&&v.S.Terrain==relief;

    internal ClimateGrid(Valley v)
    {
        farm=v;day=v.F.Day;map=v.Map;relief=v.S.Terrain;
        for(int i=0;i<top.Length;i++){
            var p=Cell.At(i);
            baseHeight[i]=top[i]=(float)v.Elevation(p.X+.5,p.Z+.5);
        }
        if(v.Diary.Nature?.Land is {} cover){
            for(int i=0;i<top.Length;i++){
                if(cover.Wood[i]<10)continue;
                top[i]+=Vegetation.BrushHeight(cover.Wood[i]);
                owner[i]=-1;
            }
        }
        var crops=v.F.Tiles.ToDictionary(t=>t.Id);
        foreach(var site in v.S.Sites){
            float h=site.Kind switch{
                "wood"=>6.15f,"apple"=>1.18f+(v.Fruit(site.Id)?.Stage??0)*1.19f,
                "house"=>5.28f,"inn"=>6.72f,"hut"=>3.68f,"shed"=>3.13f,
                "glass"=>2.51f,"kitchen"=>3.36f,"coop"=>1.97f,"fence"=>1.27f,
                "terrace"=>2.38f,"pump"=>1.63f,"market"=>3.05f,"stand"=>2.26f,"border"=>.85f,
                "yard"=>1.04f,"pot"=>.68f,"well"=>.94f,_=>0
            };
            if(site.Kind=="apple"&&v.SincePruning(site.Id) is >=0 and <6 and var after)
                h*=.78f+after*.036f;
            if(site.Kind=="bed"&&crops.GetValueOrDefault(site.Id) is {Crop.Length:>0} t)
                h=Valley.Atlas.Profiles[t.Crop].Height*.01f*t.Age/Max(1,t.Definition.Days);
            foreach(var c in site.Cells()){
                if(!c.Inside)continue;
                int i=c.Index;
                top[i]=baseHeight[i]+h;owner[i]=site.Id;
                if(site.Kind is "lake" or "pond")water[i]=1;
                if(site.Pavers||site.Kind is "house" or "hut" or "inn" or "shed" or "kitchen" or "market")
                    sealedGround[i]=1;
            }
        }
    }

    public float Shelter(Cell p,Wind wind,int ignore=0)
    {
        if(!p.Inside)return 0;
        float low=baseHeight[p.Index],shield=0;
        for(int step=1;step<=9;step++){
            var q=p.Offset(-(int)Round(wind.X*step),-(int)Round(wind.Z*step));
            if(!q.Inside)break;
            int i=q.Index;
            float h=(owner[i]==ignore?baseHeight[i]:top[i])-low;
            shield=Max(shield,(h-.18f)/(h>0?h+step*.5f:.5f)*(1-.04f*step));
        }
        return Math.Clamp(shield,0,.91f);
    }

    public LocalWind WindAt(Cell p,Wind wind,int ignore=0,bool glass=false)
    {
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));
        float shield=glass?.95f:Shelter(p,wind,ignore);
        return new(wind.Speed*(1-shield),wind.Gust*(1-shield),shield);
    }

    // Every tested spot on the farm shares one solar path. A new grid is
    // created on day change, and a change of calendar invalidates the path.
    readonly record struct Ray(float X,float Z,float Rise,bool Low)
    {
        public Ray(SunPosition sun):this(Sin(sun.Azimuth),Cos(sun.Azimuth),
            sun.Height/Sqrt(Max(.001f,1-sun.Height*sun.Height)),sun.Height<.02f){}
    }
    const int Steps=9;
    readonly Ray[] sunlight=new Ray[Steps];
    SunPosition noon;
    (int Season,int Date,int Length) sampled;
    void SampleSun(int season,int date,int length)
    {
        if(sampled==(season,date,length))return;
        sampled=(season,date,length);
        noon=SunPosition.At(season,date,length,12);
        for(int i=0;i<Steps;i++){
            float at=12.05f+((i+.5f)/Steps-.5f)*noon.Hours;
            sunlight[i]=new(SunPosition.At(season,date,length,at));
        }
    }

    public bool Shaded(Cell p,SunPosition sun,int ignore=0)=>Shaded(p,new Ray(sun),ignore);

    bool Shaded(Cell p,Ray ray,int ignore)
    {
        if(!p.Inside||ray.Low)return true;
        float dx=ray.X,dz=ray.Z,h=baseHeight[p.Index]+.18f,rise=ray.Rise;
        for(int i=1;i<=19;i++){
            var c=p.Offset((int)Round(dx*i),(int)Round(dz*i));
            if(!c.Inside)break;
            int k=c.Index;
            if((owner[k]==ignore?baseHeight[k]:top[k])>h+rise*i)return true;
        }
        return false;
    }

    internal static SoilKind GroundAt(uint seed,Cell p)
        =>(SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6,(p.Z+36)/6,79)*4);

    public LocalClimate At(Cell p,int ignore=0,bool glass=false)
    {
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));
        var f=farm.F;
        uint seed=farm.S.Seed;
        // Preserve the fixed reference hour for growth, even if a map is open.
        var wind=WindAt(p,Wind.At(seed,f.Day,f.Weather,14),ignore,glass);
        SampleSun(f.Season,f.Date,f.Options.Length);
        float h=baseHeight[p.Index],incline=0,damp=0,paving=0;
        for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++){
            var q=p.Offset(x,z);
            int r=x*x+z*z;
            if(!q.Inside||r>16)continue;
            int i=q.Index;
            if(r==1)incline=Max(incline,Abs(h-baseHeight[i]));
            damp=Max(damp,water[i]*(1-Sqrt(r)*.21f));
            paving=Max(paving,sealedGround[i]*(1-Sqrt(r)*.21f));
        }
        float hours=0,xLight=0,zLight=0;
        foreach(var ray in sunlight){
            if(Shaded(p,ray,ignore))continue;
            hours+=noon.Hours/Steps;
            xLight+=ray.X/Steps;zLight+=ray.Z/Steps;
        }
        float shade=1-hours/noon.Hours;
        float flux=f.Weather switch{"sun"=>1,"cloud"=>.66f,"rain"=>.39f,"mist"=>.48f,_=>.32f};
        float light=flux*hours*(glass?.87f:1f);
        float rain=f.Weather=="rain"?4+16*Wind.Noise(seed,day,87):0;
        float breeze=wind.Speed;
        float air=11.75f+12.8f*Sin((noon.Year-.125f)*Tau)+6*(Wind.Noise(seed,day,42)-.5f)
            +3.6f*(flux-.64f)-.11f*h+1.84f*paving-1.61f*damp-2.12f*shade;
        if(f.Weather=="snow")air=Min(-1,air);
        if(glass)air+=4.6f+light*.28f;
        float humidity=Math.Clamp(61+15*damp+10*shade+24*(1-flux)-.94f*(air-13)-1.3f*breeze+(glass?9:0),22,99);
        // During sustained precipitation the wet canopy limits drying even
        // at an exposed site. The greenhouse has its own humidity balance.
        if(!glass&&rain>0)humidity=Max(humidity,73+rain*.89f);
        if(!glass&&f.Weather=="mist")humidity=Max(humidity,88);
        var soil=GroundAt(seed,p);
        float ground=air*.81f+1.2f+light*.32f+1.1f*paving-1.84f*damp;
        float evaporation=Math.Clamp((light*.54f+Max(0,air)*.32f+breeze*.72f)*(1.23f-humidity*.01f)
            *(soil==SoilKind.Sand?1.33f:soil==SoilKind.Ton?.73f:1)*(1+.21f*incline),0,28);
        return new(light,noon.Hours,air,ground,humidity,evaporation,breeze,wind.Gust,
            wind.Shelter,incline,glass,soil,Math.Clamp(shade,0,1),glass?0:rain,h,xLight,zLight);
    }
}

public sealed partial class Valley
{
    ClimateGrid? climate;
    public ClimateGrid Climate=>climate!=null&&climate.Current(this)?climate:climate=new(this);
    // Snow cover is continuous in farm time. Use the same daily air,
    // shelter and incident sunlight as the crop model for melt.
    ClimateGrid? coverGrid;
    string coverSky="";
    float thawRate;
    public float SnowCover=>SnowAt(F.Minutes);
    float SnowAt(double minute)
    {
        float previous=S.Water.SnowAtDawn*.01f;
        float fraction=Math.Clamp((float)(minute/1440),0,1);
        if(F.Weather=="snow"){
            float snow=.72f+.6f*Wind.Noise(S.Seed,F.Day,87);
            return Math.Min(1,previous+snow*fraction);
        }
        if(previous<=0)return 0;
        var grid=Climate;
        if(coverGrid!=grid||coverSky!=F.Weather){
            coverGrid=grid;coverSky=F.Weather;
            var area=ClimateAt(Home);
            thawRate=.036f+.041f*Math.Max(0,area.Temperature)+.019f*area.SunHours+.034f*area.Rain;
        }
        return Math.Max(0,previous-thawRate*fraction);
    }
    void SettleSnow()=>S.Water.SnowAtDawn=(int)MathF.Round(100*SnowAt(1440));

    public Wind Airflow=>Wind.At(S.Seed,F.Day,F.Weather,(float)F.Minutes/60);
    public LocalClimate ClimateAt(Site site)=>Climate.At(new((int)Math.Floor(site.X),(int)Math.Floor(site.Z)),site.Id,site.Kind=="glass");
}
