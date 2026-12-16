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
        RenderingServer.GlobalShaderParameterSet("bp_wind",new Vector4(wind.X,wind.Z,wind.Speed,time));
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
        if(rebuild){
            direction=heading;
            float angle=heading*MathF.Tau/Headings;
            var flow=new Wind(MathF.Cos(angle),MathF.Sin(angle),1,1);
            int turned=0,jets=0,eddies=0;
            for(int i=0;i<Span*Span;i++){
                var p=new Cell(i%Span-36,i/Span-36);
                var local=climate.WindAt(p,flow);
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
            using var currents=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,air);
            Air().Update(currents);
            last=climate;
            changed=true;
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
    public static void BindGround(ShaderMaterial material)=>material.SetShaderParameter("tracks",Imprints());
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
            float phase=u-t*pace;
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
}

public partial class WorldView
{
    readonly WindField windMap=new();
    internal (int Turned,int Jets,int Eddies) AirPattern=>windMap.Pattern;
}
