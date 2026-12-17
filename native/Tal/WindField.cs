using Godot;

namespace Tal;

// One RGBA texel per metre. R = lee, G = transient contact, B = persistent
// ground cover, A = abundance of flowering plants. No CPU work per blade.
// A second texel carries the local air of the same model that feeds the wind
// map: R and G turn the regional heading (cosine and sine of the deflection),
// B is half the gain, A the share of eddies. B = 0 means no reading.
internal sealed class WindField
{
    const int Span=72;
    // Steps of the regional heading at which lee and detours are sampled anew.
    internal const int Headings=64;
    readonly byte[] cells=new byte[Span*Span*4];
    readonly byte[] air=new byte[Span*Span*4];
    static ImageTexture? stream;
    static ImageTexture Air()
    {
        if(stream!=null)return stream;
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        image.Fill(new(1,128/255f,127/255f,0));
        return stream=ImageTexture.CreateFromImage(image);
    }
    // Readings of the last sampling for the checks: fields whose air is turned
    // by at least ten degrees, accelerated by a gap, or caught in an eddy.
    internal (int Turned,int Jets,int Eddies) Pattern {get;private set;}
    internal static int Heading(Wind wind)=>
        ((int)MathF.Round(MathF.Atan2(wind.Z,wind.X)*Headings/MathF.Tau)+Headings)%Headings;
    readonly byte[] livingSoil=new byte[Span*Span*4];
    // What light things meet: the stream of the wind map as velocity (see
    // Cargo) and, per field, dust source, ground height, litter and blossom.
    readonly byte[] currents=new byte[Span*Span*4];
    readonly byte[] sources=new byte[Span*Span*4];
    static ImageTexture? motion,loose;
    static ImageTexture Blank(ref ImageTexture? texture,Color fill)
    {
        if(texture!=null)return texture;
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        image.Fill(fill);
        return texture=ImageTexture.CreateFromImage(image);
    }
    static ImageTexture Currents()=>Blank(ref motion,new(128/255f,128/255f,.4f,0));
    static ImageTexture Sources()=>Blank(ref loose,new(0,.5f,0,0));
    // Travel since the start of the session, summed with the clock: the
    // open air (X, Z and the metres it covered), the gust front, and the
    // cloud shadows and haze. A change of the wind changes how fast they
    // go on, never where they already are.
    double airX,airZ,airMetres,frontTravel,cloudX,cloudZ,hazeX,hazeZ;
    float lastTime=-1;
    internal Vector4 Travel=>new((float)airX,(float)airZ,(float)airMetres,(float)frontTravel);
    internal Wind CargoFlow {get;private set;}
    internal byte[] CurrentBytes=>(byte[])currents.Clone();
    internal byte[] SourceBytes=>(byte[])sources.Clone();
    internal ReadOnlySpan<byte> Pickup=>sources;
    internal int Picks {get;private set;}
    // Fields with leaves lying loose enough for the wind to take them, and
    // fields with dry, bare ground that gives dust.
    internal int LooseLeaves {get;private set;}
    internal int DustFields {get;private set;}
    (int Revision,int Ground,int Day,string Weather,bool Snow,int Open) pickedUp;
    static ImageTexture? field,below;
    public static ImageTexture Soil()
    {
        if(below!=null)return below;
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        image.Fill(new(0,0,0,0));
        return below=ImageTexture.CreateFromImage(image);
    }
    ClimateGrid? last;
    int direction=-1,cover=-1;
    float next;
    bool changed,sampling;
    readonly HashSet<int> pressed=[];
    readonly List<int> clear=[];
    static ImageTexture Map()
    {
        if(field!=null)return field;
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        image.Fill(new(0,0,.7f,.7f));
        return field=ImageTexture.CreateFromImage(image);
    }

    public static void Bind(ShaderMaterial material)
    {
        material.SetShaderParameter("habitat",Map());
        material.SetShaderParameter("airflow",Air());
    }
    public static void BindCargo(ShaderMaterial material)
    {
        Bind(material);
        material.SetShaderParameter("drift",Currents());
        material.SetShaderParameter("pickup",Sources());
    }

    // Packed once for all beds, indexed by the root of their 2 m plot.
    // R is the remaining visible stain, G the footprint, B compost/roof and
    // A the sub-percent remainder. No frame-rate-dependent drying.
    readonly byte[] work=new byte[Span*Span*4];
    readonly byte[] previousWork=new byte[Span*Span*4];
    int lastRevision=-1,minute=-1,day=-1;
    static ImageTexture? treatment;
    internal static ImageTexture SurfaceWork(){
        if(treatment!=null)return treatment;
        using var img=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);
        img.Fill(new(0,0,0,0));
        return treatment=ImageTexture.CreateFromImage(img);
    }
    static int WorkIndex(Site bed){
        int x=Math.Clamp((int)Math.Floor(bed.X+.0001)+36,0,Span-1);
        int z=Math.Clamp((int)Math.Floor(bed.Z+.0001)+36,0,Span-1);
        return (z*Span+x)*4;
    }
    internal float Stain(Site bed)=>work[WorkIndex(bed)]/255f;
    void PlotCare(Valley v){
        int stamp=(int)v.F.Minutes;
        if(lastRevision==v.Revision&&stamp==minute&&day==v.F.Day)return;
        bool first=lastRevision<0;
        lastRevision=v.Revision;minute=stamp;day=v.F.Day;
        Array.Clear(work);
        foreach(var tile in v.F.Tiles){
            var water=v.History(tile)?.LastWater;
            float fresh=water?.SurfaceWater(day,minute)??0;
            if(fresh==0&&!tile.Feed&&tile.Soil.Centilitres==0)continue;
            if(v.By(tile.Id) is not {} bed)continue;
            int k=WorkIndex(bed);
            if(fresh>0&&water!=null){
                float spread=.046f+.31f*MathF.Sqrt((float)water.Litres)+.13f*(1-fresh);
                work[k]=(byte)Mathf.Round(255*fresh);
                work[k+1]=(byte)Math.Min(255,Mathf.Round(200*spread));
            }
            work[k+2]=tile.Feed?(byte)127:(byte)0;
            work[k+3]=(byte)Mathf.Round(tile.Soil.Centilitres*25.5f);
        }
        foreach(var bed in v.S.Sites)if(bed.Kind=="glass")work[WorkIndex(bed)+2]|=128;
        if(!first&&work.AsSpan().SequenceEqual(previousWork))return;
        work.CopyTo(previousWork,0);
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,work);
        SurfaceWork().Update(map);
    }
    readonly SurfaceHistory finishes=new();
    public void Begin(Valley v,float time)
    {
        PlotCare(v);
        var wind=v.Airflow;
        float dt=lastTime<0?0:Math.Clamp(time-lastTime,0,1);
        lastTime=time;
        airX+=wind.X*wind.Speed*dt;airZ+=wind.Z*wind.Speed*dt;airMetres+=wind.Speed*dt;
        frontTravel+=Pace(wind.Speed)*dt;
        cloudX+=wind.X*(.51f+.23f*wind.Speed)*dt;cloudZ+=wind.Z*(.51f+.23f*wind.Speed)*dt;
        hazeX+=wind.X*(.037f+.013f*wind.Speed)*dt;hazeZ+=wind.Z*(.037f+.013f*wind.Speed)*dt;
        RenderingServer.GlobalShaderParameterSet("bp_wind",new Vector4(wind.X,wind.Z,wind.Speed,time));
        RenderingServer.GlobalShaderParameterSet("bp_drift",Travel);
        RenderingServer.GlobalShaderParameterSet("bp_clouds",new Vector4((float)cloudX,(float)cloudZ,(float)hazeX,(float)hazeZ));
        float fraction=(v.F.Date-1+(float)v.F.Minutes/1440)/v.F.Options.Length;
        RenderingServer.GlobalShaderParameterSet("bp_season",new Vector4(v.F.Season,fraction,
            v.SnowCover,v.F.Weather=="rain"?1:0));
        var climate=v.Climate;
        int heading=Heading(wind);
        bool rebuild=last!=climate||direction!=heading;
        sampling=rebuild||time>=next;
        if(!sampling)return;
        next=time+.108f;
        finishes.Observe(v);
        Soak(v,climate);
        if(rebuild){
            direction=heading;
            float angle=heading*MathF.Tau/Headings;
            // With the gust share of the day. Shelter, turn, gain and
            // eddies do not depend on it.
            var flow=new Wind(MathF.Cos(angle),MathF.Sin(angle),1,wind.Speed>0?wind.Gust/wind.Speed:1);
            CargoFlow=flow;
            int turned=0,jets=0,eddies=0;
            for(int i=0;i<Span*Span;i++){
                var p=new Cell(i%Span-36,i/Span-36);
                var local=climate.WindAt(p,flow);
                Stream(climate,p,flow,local,currents.AsSpan(4*i,4));
                cells[4*i]=(byte)(255*local.Shelter);
                // The shader applies the turn to the continuous regional heading.
                float cos=flow.X*local.X+flow.Z*local.Z,sin=flow.X*local.Z-flow.Z*local.X;
                air[4*i]=(byte)(128+MathF.Round(127*cos));
                air[4*i+1]=(byte)(128+MathF.Round(127*sin));
                air[4*i+2]=(byte)Math.Clamp(MathF.Round(127*local.Gain),1,255);
                air[4*i+3]=(byte)MathF.Round(255*local.Turbulence);
                if(cos<.985f)turned++;
                if(local.Character==AirCharacter.Jet)jets++;
                if(local.Character==AirCharacter.Eddy)eddies++;
            }
            Pattern=(turned,jets,eddies);
            using var turns=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,air);
            Air().Update(turns);
            using var velocity=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,currents);
            Currents().Update(velocity);
            last=climate;
            changed=true;
        }
        var picked=(v.Revision,v.GroundRevision,v.F.Day,v.F.Weather,v.SnowCover>0,v.S.Water.OpenGround);
        if(picked!=pickedUp||rebuild){
            pickedUp=picked;
            PickUp(v);
        }
        if(cover!=v.GroundRevision||rebuild){
            for(int i=0;i<Span*Span;i++){
                var layer=v.FloraAt(new(i%Span-36,i/Span-36));
                cells[4*i+2]=(byte)(178.5f*layer.Cover);
                cells[4*i+3]=(byte)(178.5f*layer.Bloom);
                livingSoil[4*i]=(byte)layer.Moss;
                livingSoil[4*i+1]=(byte)layer.Litter;
                livingSoil[4*i+2]=(byte)layer.Humus;
                livingSoil[4*i+3]=(byte)layer.Tracks;
            }
            using var ground=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,livingSoil);
            Soil().Update(ground);
            cover=v.GroundRevision;
            changed=true;
        }
        if(pressed.Count>0){
            foreach(int i in pressed){
                int amount=cells[i];
                cells[i]=(byte)Math.Max(0,amount-(amount>151?17:10));
                if(cells[i]==0)clear.Add(i);
            }
            foreach(int i in clear)pressed.Remove(i);
            clear.Clear();changed=true;
        }
    }

    internal static float Pace(float speed)=>1.53f+.53f*speed;

    // One texel of the stream for light things, the reading of the core at
    // the centre of the field: velocity along and across the regional
    // heading as a share of its speed, gust share and eddies. A wall has
    // no stream and B = 0.
    static void Stream(ClimateGrid climate,Cell p,Wind flow,LocalWind local,Span<byte> texel)
    {
        if(climate.Walled(p)){texel[0]=texel[1]=128;texel[2]=texel[3]=0;return;}
        float rate=local.Speed/flow.Speed;
        float along=rate*(local.X*flow.X+local.Z*flow.Z),across=rate*(local.Z*flow.X-local.X*flow.Z);
        texel[0]=(byte)Math.Clamp(128+MathF.Round(63*along),1,255);
        texel[1]=(byte)Math.Clamp(128+MathF.Round(63*across),1,255);
        texel[2]=(byte)Math.Clamp(MathF.Round(255*local.Gust/flow.Speed/4),1,255);
        texel[3]=(byte)MathF.Round(255*local.Turbulence);
    }

    // R: dust source of the day, G: ground height (−2.5 to 2.5 m), B: litter
    // lying open, A: blossom of the meadow. As the core reads them for the
    // wind map.
    void PickUp(Valley v)
    {
        var dust=v.DustSources();
        var occupant=new Site?[Span*Span];
        for(int n=v.S.Sites.Count-1;n>=0;n--)
            foreach(var c in v.S.Sites[n].Cells())if(c.Inside)occupant[(c.Z+36)*Span+c.X+36]=v.S.Sites[n];
        int loose=0,dusty=0;
        for(int i=0;i<Span*Span;i++){
            var p=new Cell(i%Span-36,i/Span-36);
            var ground=v.FloraAt(p);
            var site=occupant[i];
            int litter=site==null||!site.Solid?ground.Litter:0;
            sources[4*i]=dust[i];
            sources[4*i+1]=(byte)Math.Clamp(MathF.Round(255*((float)v.Elevation(p.X+.5,p.Z+.5)+2.5f)/5),0,255);
            sources[4*i+2]=(byte)litter;
            sources[4*i+3]=site==null?(byte)MathF.Round(255*Math.Min(1,ground.Bloom)):(byte)0;
            if(litter>=Valley.LitterSeen)loose++;
            if(dust[i]>=3)dusty++;
        }
        LooseLeaves=loose;
        DustFields=dusty;
        Picks++;
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,sources);
        Sources().Update(map);
    }

    // The way of the cargo shader on the same bytes, for the checks: where
    // something released at (x,z) has gone after the open wind covered
    // `metres`.
    internal static bool Walled(byte[] texels,float x,float z)
    {
        int cx=(int)MathF.Floor(x+36),cz=(int)MathF.Floor(z+36);
        return (uint)cx<Span&&(uint)cz<Span&&texels[4*(cz*Span+cx)+2]==0;
    }
    internal static (float X,float Z) StreamOf(byte[] texels,Wind flow,float x,float z)
    {
        if(Walled(texels,x,z))return (0,0);
        float u=Math.Clamp(x,-35.5f,35.5f)+35.5f,w=Math.Clamp(z,-35.5f,35.5f)+35.5f;
        int x0=(int)MathF.Floor(u),z0=(int)MathF.Floor(w);
        float tx=u-x0,tz=w-z0,along=0,across=0;
        for(int k=0;k<4;k++){
            int cx=Math.Min(x0+(k&1),Span-1),cz=Math.Min(z0+(k>>1),Span-1);
            float weight=((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz);
            along+=weight*(texels[4*(cz*Span+cx)]-128)/63f;
            across+=weight*(texels[4*(cz*Span+cx)+1]-128)/63f;
        }
        return (flow.X*along-flow.Z*across,flow.Z*along+flow.X*across);
    }
    internal static (float X,float Z) Carried(byte[] texels,Wind flow,float x,float z,float metres)
    {
        for(int i=0;i<16&&i<metres;i++){
            float step=Math.Min(1,metres-i);
            var a=StreamOf(texels,flow,x,z);
            float mx=x+.5f*step*a.X,mz=z+.5f*step*a.Z;
            var b=Walled(texels,mx,mz)?a:StreamOf(texels,flow,mx,mz);
            float nx=x+step*b.X,nz=z+step*b.Z;
            if(Walled(texels,nx,nz)){
                if(!Walled(texels,nx,z))nz=z;
                else if(!Walled(texels,x,nz))nx=x;
                else{nx=x;nz=z;}
            }
            x=nx;z=nz;
        }
        return (x,z);
    }

    public void Touch(Vector3 point,float strength)
    {
        if(!sampling)return;
        float u=point.X+35.5f,v=point.Z+35.5f;
        int x=(int)MathF.Floor(u),z=(int)MathF.Floor(v);
        for(int a=x;a<=x+1;a++)for(int b=z;b<=z+1;b++){
            if((uint)a>=Span||(uint)b>=Span)continue;
            int i=(b*Span+a)*4+1;
            float d=(u-a)*(u-a)+(v-b)*(v-b);
            float pressure=strength*(1-Mathf.SmoothStep(.03f,1.27f,d));
            if(pressure*255<=cells[i])continue;
            cells[i]=(byte)(255*pressure);
            pressed.Add(i);
            changed=true;
        }
    }

    // Each small patch stores a projected sole centre, yaw and landing time.
    // The outline is evaluated in metres directly on the terrain and paving
    // so it follows their relief without a second floating ground surface.
    const int TrackSize=Span*3;
    static ImageTexture? imprints;
    static ImageTexture Imprints(){
        if(imprints!=null)return imprints;
        using var img=Image.CreateEmpty(TrackSize,TrackSize,false,Image.Format.Rgbaf);
        img.Fill(new(0,0,0,0));
        return imprints=ImageTexture.CreateFromImage(img);
    }
    readonly byte[] bootMap=new byte[TrackSize*TrackSize*4*sizeof(float)];
    bool stamped=true;
    internal int Impressions {get;private set;}
    public static void BindGround(ShaderMaterial material)
    {
        material.SetShaderParameter("tracks",Imprints());
        BindWater(material);
    }
    // The meadow reads the same moisture per field as the ground below it.
    public static void BindWater(ShaderMaterial material)=>material.SetShaderParameter("ground_water",Water());

    // Moisture of the ground per field for the ground shader, as the core
    // keeps it. A new day, a rain or a new building refreshes it over a dozen
    // samples, so that the morning does not stall on the whole valley.
    static ImageTexture? water;
    internal static ImageTexture Water()
    {
        if(water!=null)return water;
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.R8);
        image.Fill(new(.5f,.5f,.5f,1));
        return water=ImageTexture.CreateFromImage(image);
    }
    readonly byte[] wetness=new byte[Span*Span];
    (ClimateGrid? Grid,string Weather,int Open,int Days) soaked;
    int soaking=-1;
    internal bool Soaked=>soaking<0;
    internal byte Wetness(Cell c)=>wetness[(c.Z+36)*Span+c.X+36];
    void Soak(Valley v,ClimateGrid climate)
    {
        var key=(climate,v.F.Weather,v.S.Water.OpenGround,v.DryDays);
        bool first=soaked.Grid==null;
        if(key!=soaked){soaked=key;soaking=0;}
        if(soaking<0)return;
        for(int end=first?Span*Span:Math.Min(Span*Span,soaking+6*Span);soaking<end;soaking++){
            var c=new Cell(soaking%Span-36,soaking/Span-36);
            wetness[soaking]=(byte)MathF.Round(2.55f*(v.GroundMoisture(c)??v.S.Water.OpenGround));
        }
        if(soaking<Span*Span)return;
        soaking=-1;
        using var image=Image.CreateFromData(Span,Span,false,Image.Format.R8,wetness);
        Water().Update(image);
    }
    public void Print(Vector3 centre,Vector3 heading,float clock){
        int Cell(float p)=>Mathf.FloorToInt((p+36)*3);
        var prints=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,float>(bootMap.AsSpan());
        float angle=MathF.Atan2(heading.X,heading.Z);
        for(int z=Cell(centre.Z-.16f);z<=Cell(centre.Z+.16f);z++)
        for(int x=Cell(centre.X-.16f);x<=Cell(centre.X+.16f);x++){
            if((uint)x>=TrackSize||(uint)z>=TrackSize)continue;
            int p=(z*TrackSize+x)*4;
            prints[p]=centre.X;prints[p+1]=centre.Z;prints[p+2]=angle;prints[p+3]=clock+1;
        }
        Impressions++;
        stamped=true;
    }
    void UploadSteps(){
        if(!stamped)return;
        using var map=Image.CreateFromData(TrackSize,TrackSize,false,Image.Format.Rgbaf,bootMap);
        Imprints().Update(map);
        stamped=false;
    }

    public const string Imprint="""
        uniform sampler2D tracks : filter_nearest, repeat_disable;
        float print_mask(vec2 point,float clock){
            if(max(abs(point.x),abs(point.y))>=36.)return 0.;
            vec4 shoe=texelFetch(tracks,ivec2(floor((point+36.)*3.)),0);
            float age=clock+1.-shoe.w;
            if(shoe.w<.5||age<0.||age>24.)return 0.;
            vec2 dir=vec2(sin(shoe.z),cos(shoe.z));
            vec2 rel=point-shoe.xy;
            vec2 sole=vec2(dot(rel,vec2(dir.y,-dir.x)),dot(rel,dir));
            float tip=length((sole-vec2(0.,.042))*vec2(16.7,10.6));
            float heel=length((sole+vec2(0.,.086))*vec2(18.,19.));
            float edge=min(tip,heel);
            float tread=abs(fract((sole.y+abs(sole.x)*.51)*31.)-.5);
            float lug=mix(.42,1.,smoothstep(.055,.177,tread));
            return (1.-smoothstep(.78,1.08,edge))*lug*(1.-smoothstep(3.,24.,age));
        }
        """;

    public void End()
    {
        UploadSteps();
        if(!changed)return;
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,cells);
        Map().Update(map);
        changed=false;
    }

    public const string Code="""
        global uniform vec4 bp_wind;
        global uniform vec4 bp_drift;
        global uniform vec4 bp_clouds;
        global uniform vec4 bp_season;
        global uniform vec4 bp_light;
        global uniform vec4 bp_weather;
        uniform sampler2D habitat : filter_linear,repeat_disable;
        uniform sampler2D airflow : filter_linear,repeat_disable,hint_default_transparent;
        vec4 surroundings(vec2 p){
            if(max(abs(p.x),abs(p.y))>35.98)return vec4(0.,0.,1.,1.);
            return textureLod(habitat,p/72.+.5,0.)*vec4(1.,1.,1.4285714,1.4285714);
        }
        // Turn (cosine, sine), gain and eddy share of the air at this place.
        // The turn is not normalised: between forward and reversed flow the
        // mean motion passes through calm.
        vec4 local_air(vec2 p){
            if(max(abs(p.x),abs(p.y))>35.98)return vec4(1.,0.,1.,0.);
            vec4 a=textureLod(airflow,p/72.+.5,0.);
            if(a.b<.002)return vec4(1.,0.,1.,0.);
            return vec4(a.rg*2.007874-1.007874,a.b*2.007874,a.a);
        }
        // A travelling pressure front with crosswind eddies and slower return
        // on taller stems. Spatial phase is shared across every mesh and LOD.
        // The front travels with the regional wind. Each place bends along
        // its own air: around corners, faster in gaps, restless and without
        // a lasting heading in the eddies behind walls. Crowns reach above
        // the lee into faster air.
        // An elastic body also needs to know what it answers: heading is
        // the air at its place, gust holds the strength of the front, the
        // seconds since its crest passed and the seconds between two crests.
        vec2 breeze_front(vec3 p,float delay,float shelter,out vec2 heading,out vec3 gust){
            vec2 along=bp_wind.xy;
            vec2 side=vec2(-along.y,along.x);
            float rate=bp_wind.z;
            float t=bp_wind.w-delay;
            float u=dot(along,p.xz),v=dot(side,p.xz);
            float pace=1.53+.53*rate;
            // The front has come bp_drift.w along at the pace of each
            // moment. A new wind changes its speed, never its place.
            float phase=u-bp_drift.w+delay*pace;
            float wave=sin(phase*.59+.61*sin(v*.4-t*.71));
            float front=smoothstep(-.71,.79,sin(phase*.247+v*.164+.77*wave));
            float return_sway=sin(1.71*t-.33*u+.71*v-p.y*.47);
            float crosswind=.18*sin(v*.81+phase*1.14)+.12*return_sway;
            vec4 air=local_air(p.xz);
            float aloft=smoothstep(2.,6.5,p.y);
            vec2 turn=mix(air.xy,vec2(1.,0.),aloft);
            vec2 here=along*turn.x+side*turn.y;
            vec2 across=vec2(-here.y,here.x);
            float churn=air.w*(1.-aloft);
            float lee=shelter*(1.-.7*aloft);
            float drive=(1.-lee)*max(1.,mix(air.z,1.,aloft))*(1.+.26*aloft);
            float whirl=sin(2.9*t+2.3*p.x-1.7*p.z)*sin(1.3*t-1.1*p.x-2.1*p.z+1.9);
            float twist=sin(3.7*t-1.9*p.x+2.6*p.z+.7)*cos(1.7*t+.8*p.x+1.3*p.z);
            float force=clamp(rate*.196,0.,2.25);
            heading=here;
            gust=vec3(drive*force,mod(1.5707963-phase*.247-v*.164,6.2831853)*4.048583/pace,25.437988/pace);
            return ((here*(.155+.67*front+.29*wave+.12*return_sway)*(1.-.4*churn)+across*crosswind)*drive
                +(along*whirl+side*twist)*.3*churn)*force;
        }
        vec2 breeze(vec3 p,float delay,float shelter){
            vec2 heading;
            vec3 gust;
            return breeze_front(p,delay,shelter,heading,gust);
        }
        // What is left of a swing: it starts at the crest, runs with the
        // body's own period, dies away within its settling time and has
        // gone before the next crest arrives.
        float rebound(vec3 gust,float period,float settle){
            return exp(-gust.y/settle)*sin(6.2831853*gust.y/period)*(1.-smoothstep(.72,1.,gust.y/gust.z));
        }
        """;

    // Light things in the stream of the wind map, after Code. drift: RG
    // motion along and across the regional heading (128 still, 63 per share
    // of its speed), B gust share / 4 and 0 inside a wall, A eddies.
    // pickup: R dust source, G ground height, B litter, A blossom.
    public const string Cargo="""
        global uniform vec4 bp_focus;
        uniform sampler2D drift : filter_linear,repeat_disable,hint_default_transparent;
        uniform sampler2D pickup : filter_linear,repeat_disable,hint_default_transparent;
        bool walled(vec2 p){
            vec2 q=floor(p+36.);
            if(q.x<0.||q.y<0.||q.x>71.||q.y>71.)return false;
            return texelFetch(drift,ivec2(q),0).b<.002;
        }
        // Motion in world axes as a share of the regional speed, gust share
        // and eddies at p. Beyond the valley the edge of the field holds.
        vec4 air_stream(vec2 p){
            if(walled(p))return vec4(0.);
            vec4 a=textureLod(drift,(clamp(p,-35.5,35.5)+36.)/72.,0.);
            vec2 rel=(a.rg*255.-128.)/63.;
            vec2 along=bp_wind.xy;
            return vec4(along*rel.x+vec2(-along.y,along.x)*rel.y,a.b*4.,a.a);
        }
        // Where something released at p has gone once the open wind has
        // covered `metres`: midpoint steps of one metre that slide along
        // walls, as ClimateGrid.Drift in the core. At most 16 m.
        vec2 carried(vec2 p,float metres){
            for(int i=0;i<16;i++){
                float step=min(1.,metres-float(i));
                if(step<=0.)break;
                vec2 a=air_stream(p).xy;
                vec2 m=p+.5*step*a;
                vec2 b=walled(m)?a:air_stream(m).xy;
                vec2 n=p+step*b;
                if(walled(n)){
                    if(!walled(vec2(n.x,p.y)))n.y=p.y;
                    else if(!walled(vec2(p.x,n.y)))n.x=p.x;
                    else n=p;
                }
                p=n;
            }
            return p;
        }
        vec4 ground_of(vec2 p){return textureLod(pickup,(clamp(p,-35.5,35.5)+36.)/72.,0.);}
        float ground_at(vec2 p){return ground_of(p).g*5.-2.5;}
        // Seconds since the crest of the gust front passed p and seconds
        // between two crests, as in breeze_front.
        vec2 gust_clock(vec2 p){
            vec2 along=bp_wind.xy;
            float pace=1.53+.53*bp_wind.z;
            float phase=dot(along,p)-bp_drift.w;
            float v=dot(vec2(-along.y,along.x),p);
            return vec2(mod(1.5707963-phase*.247-v*.164,6.2831853)*4.048583/pace,25.437988/pace);
        }
        uint roll(uint a,uint b){
            uint h=a*747796405u+b*2891336453u+1442695041u;
            h=((h>>16u)^h)*73244475u;
            h=((h>>16u)^h)*73244475u;
            return (h>>16u)^h;
        }
        vec2 roll2(uint a,uint b){uint h=roll(a,b);return vec2(float(h&65535u),float(h>>16u))/65535.;}
        // A spot of a tile of `span` metres around the view, new for each life.
        vec2 tile_spot(vec2 centre,vec2 r,float span){return centre+mod(r*span-centre+.5*span,span)-.5*span;}
        """;
}

public partial class WorldView
{
    readonly WindField windMap=new();
    internal (int Turned,int Jets,int Eddies) AirPattern=>windMap.Pattern;
    internal WindField AirCargo=>windMap;
}
