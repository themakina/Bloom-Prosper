using static System.MathF;

namespace Tal;

/// <summary>A sound that belongs to a place. Level 0 means it cannot be heard from the listening spot.</summary>
public readonly record struct Source(float Level,float X,float Z);

/// <summary>An animal that calls now and then from its perch.</summary>
public readonly record struct Caller(string Key,float PerMinute,float Level,float X,float Z);

/// <summary>
/// What can be heard at one spot of the valley at this moment. The model only
/// reads the world: season, hour, weather, wind, snow and what stands or lives
/// nearby. It is the single source for the game's ambience, so the client
/// plays what the simulation shows and nothing that contradicts it.
/// </summary>
public sealed class Soundscape
{
    public float Daylight{get;private set;}
    /// <summary>1 around sunrise, when most birds sing.</summary>
    public float Dawn{get;private set;}
    public float Dusk{get;private set;}
    /// <summary>Wind at the listening spot, 0 to 1. Half of it is the open valley, half what reaches the spot behind hedges and buildings.</summary>
    public float Wind{get;private set;}
    public float Gust{get;private set;}
    public float Rain{get;private set;}
    /// <summary>Likelihood of distant thunder. Only heavy rain with strong gusts brings it.</summary>
    public float Storm{get;private set;}
    /// <summary>Snow on the ground swallows sound.</summary>
    public float Muffle{get;private set;}
    public float Crickets{get;private set;}
    public bool Indoors{get;private set;}
    public Source Leaves{get;private set;}
    public Source Bees{get;private set;}
    public Source Frogs{get;private set;}
    public Source Shore{get;private set;}
    public Source Glass{get;private set;}
    public Source Drip{get;private set;}
    /// <summary>Roof water running into the barrel of the rain station while it rains and the inlet is open.</summary>
    public Source Barrel{get;private set;}
    public Source Voices{get;private set;}
    public Source Machine{get;private set;}
    public List<Caller> Callers{get;}=[];

    /// <summary>Calls per minute of one animal, summed over its perches.</summary>
    public float Rate(string key)
    {
        float sum=0;
        foreach(var caller in Callers)if(caller.Key==key)sum+=caller.PerMinute;
        return sum;
    }

    static float Smooth(float from,float to,float x)
    {
        float t=Math.Clamp((x-from)/(to-from),0,1);
        return t*t*(3-2*t);
    }
    static float Bump(float hour,float centre,float width)=>Math.Clamp(1-Abs(hour-centre)/width,0,1);
    static float Near(float distance,float range)=>Pow(Math.Clamp(1-distance/range,0,1),1.5f);

    /// <summary>A bed counts as flowering from the second third of its growth, like the bees shown above it.</summary>
    public static bool Flowering(Bloom.Tile bed)=>bed.Crop.Length>0&&bed.Age>0&&
        (bed.Ready||bed.Round>0||1+bed.Age*3/Math.Max(1,bed.Definition.Days)>=2);

    // How much each bird sings in spring, summer, autumn and winter.
    static readonly Dictionary<string,float[]> seasons=new(){
        ["finch"]=[1,.6f,.35f,0],["tit"]=[1,.6f,.6f,.45f],["chiff"]=[1,.55f,0,0],["blackbird"]=[1,.6f,.15f,0],
        ["robin"]=[.2f,.15f,1,1],["pigeon"]=[.8f,1,.6f,0],["crow"]=[.15f,.15f,1,1],["owl"]=[1,.8f,1.3f,1.3f],
        ["sparrow"]=[1,1,1,.6f],["lark"]=[1,.7f,0,0]};

    public static Soundscape At(Valley v,double x,double z)
    {
        var f=v.F;
        int season=Math.Clamp(f.Season,0,3),length=Math.Max(1,f.Options.Length);
        float hour=(float)f.Minutes/60f,part=Math.Clamp((f.Date-1f)/length,0,1);
        var sun=SunPosition.At(season,f.Date,length,hour);
        string sky=f.Weather;
        bool rain=sky=="rain",snow=sky=="snow",mist=sky=="mist",fair=sky is "sun" or "cloud";
        var cell=new Cell((int)Math.Floor(x),(int)Math.Floor(z));
        var air=v.Airflow;
        var local=cell.Inside?v.Climate.WindAt(cell,air):new LocalWind(air.Speed,air.Gust,0);
        var s=new Soundscape{
            Daylight=Smooth(-.145f,.12f,sun.Height),
            Dawn=Bump(hour,12.05f-sun.Hours/2+.5f,1.7f),Dusk=Bump(hour,12.05f+sun.Hours/2-.4f,1.6f),
            Indoors=v.Hall.Indoors(cell),
            Wind=Math.Clamp((local.Speed+air.Speed)/14,0,1),Gust=Math.Clamp((local.Gust-local.Speed)/7,0,1),
            Rain=rain?Math.Clamp(.32f+air.Speed*.059f,.33f,1):0,
            Storm=rain?Smooth(11,17,air.Gust):0,
            Muffle=Math.Clamp(v.SnowCover+(snow?.2f:0),0,1)};

        // The nearest place of each kind decides what reaches the listener.
        float treeAt=float.MaxValue,woodAt=float.MaxValue,beesAt=float.MaxValue,waterAt=float.MaxValue,glassAt=float.MaxValue;
        float roofAt=float.MaxValue,ridgeAt=float.MaxValue,coolAt=float.MaxValue,coopAt=float.MaxValue,barrelAt=float.MaxValue;
        Site? tree=null,wood=null,flowers=null,water=null,glass=null,roof=null,ridge=null,cool=null,coop=null,barrel=null;
        int trees=0;
        float coolLevel=0;
        Dictionary<int,Bloom.Tile>? beds=null;
        foreach(var site in v.S.Sites){
            float dx=(float)(site.X-x),dz=(float)(site.Z-z),distance=Sqrt(dx*dx+dz*dz);
            void Closer(ref float best,ref Site? found){if(distance<best){best=distance;found=site;}}
            switch(site.Kind){
                case "wood" or "apple":
                    if(site.Kind=="apple"&&v.Fruit(site.Id)?.Stage<2)break;
                    if(distance<48)trees++;
                    Closer(ref treeAt,ref tree);
                    if(site.Kind=="wood")Closer(ref woodAt,ref wood);
                    if(season==0)Closer(ref beesAt,ref flowers);
                    break;
                case "bed":
                    beds??=f.Tiles.ToDictionary(t=>t.Id);
                    if(beds.TryGetValue(site.Id,out var bed)&&Flowering(bed))Closer(ref beesAt,ref flowers);
                    break;
                case "pot" or "border":Closer(ref beesAt,ref flowers);break;
                case "lake" or "pond":Closer(ref waterAt,ref water);break;
                case "glass":Closer(ref glassAt,ref glass);break;
                case "pump":if(rain&&v.Connected(site.Id))Closer(ref barrelAt,ref barrel);break;
                case "hut" or "house" or "inn" or "shed" or "coop":
                    Closer(ref roofAt,ref roof);
                    if(site.Kind is "hut" or "inn" or "coop")Closer(ref ridgeAt,ref ridge);
                    if(site.Kind=="coop"&&v.S.Flocks.Any(group=>group.Id==site.Id&&group.Birds.Any(bird=>bird.Male&&bird.Adult)))
                        Closer(ref coopAt,ref coop);
                    if(site.Kind=="shed"&&v.Cold(site.Id) is {Mode:>0,Racks:>0} room&&distance<coolAt){
                        coolAt=distance;cool=site;coolLevel=room.Mode==2?1:.75f;
                    }
                    break;
            }
        }
        static Source Place(Site? site,float level)=>site==null||level<=.001f?default:new(level,(float)site.X,(float)site.Z);

        float foliage=season switch{0=>.75f,1=>1,2=>.9f,_=>.12f};
        s.Leaves=Place(tree,Near(treeAt,30)*Math.Clamp(air.Speed/6.5f,.12f,1)*foliage);

        bool flying=season<3&&s.Daylight>.3f&&fair;
        float meadow=cell.Inside&&v.At(cell)==null&&v.FloraAt(cell).Bloom>=.7f?1:0;
        float garden=Near(beesAt,10);
        if(flying&&Max(meadow,garden)>0){
            float level=Max(meadow*.7f,garden)*(season==2?.5f:1);
            s.Bees=meadow*.7f>garden||flowers==null?new(level,(float)x,(float)z):new(level,(float)flowers.X,(float)flowers.Z);
        }

        float night=1-Smooth(.3f,.75f,s.Daylight);
        float croak=season<=1?Max(night,rain||mist?.45f:0):0;
        bool reeds=water!=null&&v.S.Fishery?.Pools.Find(pool=>pool.Id==water.Id)?.Reeds==true;
        s.Frogs=Place(water,Near(waterAt,34)*croak*(reeds?1:.8f));
        s.Shore=Place(water,Near(waterAt,15)*(.3f+.7f*Math.Clamp(air.Speed/9,0,1))*(season==3?.4f:1));
        s.Glass=Place(glass,Near(glassAt,18)*s.Rain);
        s.Drip=Place(roof,Near(roofAt,12)*s.Rain);
        s.Barrel=Place(barrel,Near(barrelAt,11)*s.Rain);
        s.Machine=Place(cool,Near(coolAt,13)*coolLevel);

        // Two or more people standing together are heard as a murmur.
        int crowd=0;
        float crowdX=0,crowdZ=0;
        foreach(var person in v.S.People){
            if(person.Id==0||v.Indoors(person))continue;
            float dx=(float)(person.X-x),dz=(float)(person.Z-z);
            if(dx*dx+dz*dz>121)continue;
            crowd++;crowdX+=(float)person.X;crowdZ+=(float)person.Z;
        }
        if(crowd>=2&&s.Daylight>.2f)s.Voices=new(Math.Clamp(.4f+.2f*(crowd-2),0,1),crowdX/crowd,crowdZ/crowd);

        float yearly=season switch{1=>1,2=>Math.Clamp(1.2f-part*1.6f,0,.7f),0=>Math.Clamp(part*1.4f-.8f,0,.5f),_=>0};
        float chirp=Max(1-Smooth(.2f,.62f,s.Daylight),season==1&&sky=="sun"?.28f*Smooth(.7f,.95f,s.Daylight):0);
        s.Crickets=fair||mist?yearly*chirp*(1-s.Muffle)*(1-.5f*s.Wind):0;

        // Birds. Rain, snow and strong wind keep most of them quiet. Dawn is their hour.
        float song=(rain?.12f:snow?.3f:mist?.6f:1)*(1-.5f*Smooth(.6f,1,s.Wind));
        float day=Smooth(.35f,.7f,s.Daylight),active=Max(day,s.Dawn)*(1+1.5f*s.Dawn);
        const float calm=.6f;
        float Share(string key)=>seasons[key][season];
        void Call(string key,float perMinute,float level,float px,float pz)
        {
            if(perMinute>.004f&&level>.01f)s.Callers.Add(new(key,perMinute*calm,Math.Clamp(level,0,1),px,pz));
        }
        if(tree!=null){
            float level=Math.Clamp(1.15f-treeAt/75,.2f,1),density=Math.Clamp(trees/4f,.4f,1.5f);
            float tx=(float)tree.X,tz=(float)tree.Z;
            Call("finch",.9f*Share("finch")*active*song*density,level,tx,tz);
            Call("tit",1.1f*Share("tit")*active*song*density,level,tx,tz);
            float twilight=Max(s.Dawn,s.Dusk);
            Call("blackbird",Share("blackbird")*(1.5f*twilight*(rain?.5f:song)+.25f*day*song),level,tx,tz);
            Call("robin",.8f*Share("robin")*Max(day,twilight)*(rain?.4f:snow?.7f:1),level,tx,tz);
            var far=wood??tree;
            float farAt=wood!=null?woodAt:treeAt,distant=Math.Clamp(1.1f-farAt/120,.2f,.7f);
            float fx=(float)far.X,fz=(float)far.Z;
            Call("chiff",.8f*Share("chiff")*active*song*density,Math.Clamp(1.15f-farAt/75,.2f,1),fx,fz);
            Call("pigeon",.4f*Share("pigeon")*day*song,distant,fx,fz);
            Call("crow",.55f*Share("crow")*day*(rain?.6f:1),distant,fx,fz);
            Call("owl",.9f*Share("owl")*(1-Smooth(.02f,.2f,s.Daylight))*(rain?.15f:1),distant,fx,fz);
            if(wood!=null){
                float spring=season==0?1:season==1&&part<.34f?.6f:0;
                Call("cuckoo",.45f*spring*day*song*(hour<13?1:.5f),distant*.85f,fx,fz);
            }
        }
        if(ridge!=null&&s.Daylight>.59f&&(fair||mist))
            Call("sparrow",1.6f*Share("sparrow")*song,Math.Clamp(1-ridgeAt/45,.15f,1),(float)ridge.X,(float)ridge.Z);
        if(fair&&s.Daylight>.24f){
            float swifts=season==1?1:season==0&&part>.5f?.5f:0;
            Call("swift",1.1f*swifts*(1+.8f*s.Dusk),.55f,(float)x+12,(float)z-8);
            if(s.Daylight>.6f)Call("lark",.8f*Share("lark")*song,.6f,(float)x-15,(float)z-20);
        }
        if(coop!=null)
            Call("rooster",(1.4f*s.Dawn+.07f*day)*(rain?.5f:1),Math.Clamp(1-coopAt/60,.1f,1),(float)coop.X,(float)coop.Z);
        return s;
    }

    /// <summary>What a step sounds like where this person walks: paving, gravel, grass, snow or puddle.</summary>
    public static string Footing(Valley v,Agent walker)
    {
        if(v.Hall.Contains(walker.At))return "paving";
        string ground=v.Map.Speed(walker.Next??walker.At) switch{>2.45=>"paving",>1.5=>"gravel",_=>"grass"};
        float snow=v.SnowCover;
        if(snow>.3f&&(ground!="paving"||snow>.6f))return "snow";
        return v.F.Weather=="rain"&&ground!="paving"?"puddle":ground;
    }
}
