using Godot;  // ↳ Importiert Godot

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// One RGBA texel per metre. R = lee, G = transient contact, B = persistent
// ground cover, A = abundance of flowering plants. No CPU work per blade.
// A second texel carries the local air of the same model that feeds the wind
// map: R and G turn the regional heading (cosine and sine of the deflection),
// B is half the gain, A the share of eddies. B = 0 means no reading.
internal sealed class WindField  // ↳ Definiert die Klasse WindField
{  // ↳ Beginn von WindField
    const int Span=72;  // ↳ Initialisiert Span mit 72
    // Steps of the regional heading at which lee and detours are sampled anew.
    internal const int Headings=64;  // ↳ Initialisiert Headings mit 64
    readonly byte[] cells=new byte[Span*Span*4];  // ↳ Initialisiert cells mit new byte[Span*Span*4]
    readonly byte[] air=new byte[Span*Span*4];  // ↳ Initialisiert air mit new byte[Span*Span*4]
    static ImageTexture? stream;  // ↳ Legt stream vom Typ ImageTexture? an
    static ImageTexture Air()  // ↳ Definiert Air mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Air
        if(stream!=null)return stream;  // ↳ Liefert stream, falls stream!=null
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Span,Span,false,Image…
        image.Fill(new(1,128/255f,127/255f,0));  // ↳ Ruft image.Fill auf
        return stream=ImageTexture.CreateFromImage(image);  // ↳ Liefert stream=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Air
    // Readings of the last sampling for the checks: fields whose air is turned
    // by at least ten degrees, accelerated by a gap, or caught in an eddy.
    internal (int Turned,int Jets,int Eddies) Pattern {get;private set;}  // ↳ Definiert die Eigenschaft Pattern vom Typ (int Turned,int Jets,int Eddies)
    internal static int Heading(Wind wind)=>  // ↳ Heading liefert ((int)MathF.Round(MathF.Atan2(wind.Z,wind…
        ((int)MathF.Round(MathF.Atan2(wind.Z,wind.X)*Headings/MathF.Tau)+Headings)%Headings;  // ↳ Verknüpft die Teilausdrücke mit %
    readonly byte[] livingSoil=new byte[Span*Span*4];  // ↳ Initialisiert livingSoil mit new byte[Span*Span*4]
    // What light things meet: the stream of the wind map as velocity (see
    // Cargo) and, per field, dust source, ground height, litter and blossom.
    readonly byte[] currents=new byte[Span*Span*4];  // ↳ Initialisiert currents mit new byte[Span*Span*4]
    readonly byte[] sources=new byte[Span*Span*4];  // ↳ Initialisiert sources mit new byte[Span*Span*4]
    static ImageTexture? motion,loose;  // ↳ Legt motion, loose vom Typ ImageTexture? an
    static ImageTexture Blank(ref ImageTexture? texture,Color fill)  // ↳ Definiert Blank mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Blank
        if(texture!=null)return texture;  // ↳ Liefert texture, falls texture!=null
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Span,Span,false,Image…
        image.Fill(fill);  // ↳ Ruft image.Fill mit fill auf
        return texture=ImageTexture.CreateFromImage(image);  // ↳ Liefert texture=ImageTexture.CreateFromImage(image…
    }  // ↳ Ende von Blank
    static ImageTexture Currents()=>Blank(ref motion,new(128/255f,128/255f,.4f,0));  // ↳ Currents liefert Blank(ref motion,new(128/255f,128/255f,.4f…
    static ImageTexture Sources()=>Blank(ref loose,new(0,.5f,0,0));  // ↳ Sources liefert Blank(ref loose,new(0,.5f,0,0))
    // Travel since the start of the session, summed with the clock: the
    // open air (X, Z and the metres it covered), the gust front, and the
    // cloud shadows and haze. A change of the wind changes how fast they
    // go on, never where they already are.
    double airX,airZ,airMetres,frontTravel,cloudX,cloudZ,hazeX,hazeZ;  // ↳ Legt airX, airZ, airMetres, frontTravel, cloudX, cloudZ, hazeX, hazeZ vom Typ double an
    float lastTime=-1;  // ↳ Initialisiert lastTime mit -1
    internal Vector4 Travel=>new((float)airX,(float)airZ,(float)airMetres,(float)frontTravel);  // ↳ Travel liefert eine neue Instanz mit ((float)airX,(float)airZ,(float)airMetres,…
    internal Wind CargoFlow {get;private set;}  // ↳ Definiert die Eigenschaft CargoFlow vom Typ Wind
    internal byte[] CurrentBytes=>(byte[])currents.Clone();  // ↳ CurrentBytes liefert (byte[])currents.Clone()
    internal byte[] SourceBytes=>(byte[])sources.Clone();  // ↳ SourceBytes liefert (byte[])sources.Clone()
    internal ReadOnlySpan<byte> Pickup=>sources;  // ↳ Pickup liefert sources
    internal int Picks {get;private set;}  // ↳ Definiert die Eigenschaft Picks vom Typ int
    // Fields with leaves lying loose enough for the wind to take them, and
    // fields with dry, bare ground that gives dust.
    internal int LooseLeaves {get;private set;}  // ↳ Definiert die Eigenschaft LooseLeaves vom Typ int
    internal int DustFields {get;private set;}  // ↳ Definiert die Eigenschaft DustFields vom Typ int
    (int Revision,int Ground,int Day,string Weather,bool Snow,int Open) pickedUp;  // ↳ Legt pickedUp vom Typ (int Revision,int Ground,int Day,string… an
    static ImageTexture? field,below;  // ↳ Legt field, below vom Typ ImageTexture? an
    public static ImageTexture Soil()  // ↳ Definiert Soil mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Soil
        if(below!=null)return below;  // ↳ Liefert below, falls below!=null
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Span,Span,false,Image…
        image.Fill(new(0,0,0,0));  // ↳ Ruft image.Fill mit new(0,0,0,0) auf
        return below=ImageTexture.CreateFromImage(image);  // ↳ Liefert below=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Soil
    ClimateGrid? last;  // ↳ Legt last vom Typ ClimateGrid? an
    int direction=-1,cover=-1;  // ↳ Legt direction, cover vom Typ int an
    float next;  // ↳ Legt next vom Typ float an
    bool changed,sampling;  // ↳ Legt changed, sampling vom Typ bool an
    readonly HashSet<int> pressed=[];  // ↳ Initialisiert pressed mit []
    readonly List<int> clear=[];  // ↳ Initialisiert clear mit []
    static ImageTexture Map()  // ↳ Definiert Map mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Map
        if(field!=null)return field;  // ↳ Liefert field, falls field!=null
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert image mit Image.CreateEmpty(Span,Span,false,Image…
        image.Fill(new(0,0,.7f,.7f));  // ↳ Ruft image.Fill mit new(0,0,.7f,.7f) auf
        return field=ImageTexture.CreateFromImage(image);  // ↳ Liefert field=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Map

    public static void Bind(ShaderMaterial material)  // ↳ Definiert die Aktion Bind
    {  // ↳ Beginn von Bind
        material.SetShaderParameter("habitat",Map());  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("airflow",Air());  // ↳ Ruft material.SetShaderParameter auf
    }  // ↳ Ende von Bind
    public static void BindCargo(ShaderMaterial material)  // ↳ Definiert die Aktion BindCargo
    {  // ↳ Beginn von BindCargo
        Bind(material);  // ↳ Ruft Bind mit material auf
        material.SetShaderParameter("drift",Currents());  // ↳ Ruft material.SetShaderParameter auf
        material.SetShaderParameter("pickup",Sources());  // ↳ Ruft material.SetShaderParameter auf
    }  // ↳ Ende von BindCargo

    // Packed once for all beds, indexed by the root of their 2 m plot.
    // R is the remaining visible stain, G the footprint, B compost/roof and
    // A the sub-percent remainder. No frame-rate-dependent drying.
    readonly byte[] work=new byte[Span*Span*4];  // ↳ Initialisiert work mit new byte[Span*Span*4]
    readonly byte[] previousWork=new byte[Span*Span*4];  // ↳ Initialisiert previousWork mit new byte[Span*Span*4]
    int lastRevision=-1,minute=-1,day=-1;  // ↳ Legt lastRevision, minute, day vom Typ int an
    static ImageTexture? treatment;  // ↳ Legt treatment vom Typ ImageTexture? an
    internal static ImageTexture SurfaceWork(){  // ↳ Definiert SurfaceWork mit Rückgabetyp ImageTexture
        if(treatment!=null)return treatment;  // ↳ Liefert treatment, falls treatment!=null
        using var img=Image.CreateEmpty(Span,Span,false,Image.Format.Rgba8);  // ↳ Initialisiert img mit Image.CreateEmpty(Span,Span,false,Image…
        img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
        return treatment=ImageTexture.CreateFromImage(img);  // ↳ Liefert treatment=ImageTexture.CreateFromImage(img…
    }  // ↳ Ende von SurfaceWork
    static int WorkIndex(Site bed){  // ↳ Definiert WorkIndex mit Rückgabetyp int
        int x=Math.Clamp((int)Math.Floor(bed.X+.0001)+36,0,Span-1);  // ↳ Initialisiert x mit den begrenzten Wert aus ((int)Math.Floor(bed.X+.0001)+36,0,Span-1)
        int z=Math.Clamp((int)Math.Floor(bed.Z+.0001)+36,0,Span-1);  // ↳ Initialisiert z mit den begrenzten Wert aus ((int)Math.Floor(bed.Z+.0001)+36,0,Span-1)
        return (z*Span+x)*4;  // ↳ Liefert (z*Span+x)*4
    }  // ↳ Ende von WorkIndex
    internal float Stain(Site bed)=>work[WorkIndex(bed)]/255f;  // ↳ Stain liefert work[WorkIndex(bed)]/255f
    void PlotCare(Valley v){  // ↳ Definiert die Aktion PlotCare
        int stamp=(int)v.F.Minutes;  // ↳ Initialisiert stamp mit (int)v.F.Minutes
        if(lastRevision==v.Revision&&stamp==minute&&day==v.F.Day)return;  // ↳ Beendet den Aufruf, falls lastRevision==v.Revision&&stamp=…
        bool first=lastRevision<0;  // ↳ Initialisiert first mit lastRevision<0
        lastRevision=v.Revision;minute=stamp;day=v.F.Day;  // ↳ Setzt lastRevision auf v.Revision
        Array.Clear(work);  // ↳ Leert Array
        foreach(var tile in v.F.Tiles){  // ↳ Verarbeitet jedes tile aus v.F.Tiles
            var water=v.History(tile)?.LastWater;  // ↳ Initialisiert water mit v.History(tile)?.LastWater
            float fresh=water?.SurfaceWater(day,minute)??0;  // ↳ Initialisiert fresh mit water?.SurfaceWater… oder ersatzweise 0
            if(fresh==0&&!tile.Feed&&tile.Soil.Centilitres==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls fresh==0&&!tile.Feed&&tile.Soil…
            if(v.By(tile.Id) is not {} bed)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls v.By(tile.Id) is not {} bed
            int k=WorkIndex(bed);  // ↳ Initialisiert k mit WorkIndex(bed)
            if(fresh>0&&water!=null){  // ↳ Führt den Zweig aus, wenn fresh>0&&water!=null
                float spread=.046f+.31f*MathF.Sqrt((float)water.Litres)+.13f*(1-fresh);  // ↳ Initialisiert spread mit .046f+.31f*MathF.Sqrt((float)water.Litres)…
                work[k]=(byte)Mathf.Round(255*fresh);  // ↳ Setzt work[k] auf (byte)Mathf.Round(255*fresh)
                work[k+1]=(byte)Math.Min(255,Mathf.Round(200*spread));  // ↳ Setzt work[k+1] auf (byte)Math.Min(255,Mathf.Round(200*spread)…
            }  // ↳ Ende von Bedingung fresh>0&&water!=null
            work[k+2]=tile.Feed?(byte)127:(byte)0;  // ↳ Setzt work[k+2] auf je nach tile.Feed entweder (byte)127 oder (byte)0
            work[k+3]=(byte)Mathf.Round(tile.Soil.Centilitres*25.5f);  // ↳ Setzt work[k+3] auf (byte)Mathf.Round(tile.Soil.Centilitres*25…
        }  // ↳ Ende von Schleife über v.F.Tiles
        foreach(var bed in v.S.Sites)if(bed.Kind=="glass")work[WorkIndex(bed)+2]|=128;  // ↳ Verarbeitet jedes bed aus v.S.Sites
        if(!first&&work.AsSpan().SequenceEqual(previousWork))return;  // ↳ Beendet den Aufruf, falls !first&&work.AsSpan().SequenceEqual…
        work.CopyTo(previousWork,0);  // ↳ Ruft work.CopyTo auf
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,work);  // ↳ Initialisiert map mit Image.CreateFromData(Span,Span,false,Image…
        SurfaceWork().Update(map);  // ↳ Ruft SurfaceWork().Update mit map auf
    }  // ↳ Ende von PlotCare
    readonly SurfaceHistory finishes=new();  // ↳ Initialisiert finishes mit eine neue Instanz mit ()
    public void Begin(Valley v,float time)  // ↳ Definiert die Aktion Begin
    {  // ↳ Beginn von Begin
        PlotCare(v);  // ↳ Ruft PlotCare mit v auf
        LeafoutMap.Update(v);  // ↳ Austrieb der Obstbäume nach ihrer Winterruhe für die Kronen.
        var wind=v.Airflow;  // ↳ Initialisiert wind mit v.Airflow
        float dt=lastTime<0?0:Math.Clamp(time-lastTime,0,1);  // ↳ Initialisiert dt mit je nach lastTime<0 entweder 0 oder Math.Clamp…
        lastTime=time;  // ↳ Setzt lastTime auf time
        airX+=wind.X*wind.Speed*dt;airZ+=wind.Z*wind.Speed*dt;airMetres+=wind.Speed*dt;  // ↳ Ergänzt airX um wind.X*wind.Speed*dt
        frontTravel+=Pace(wind.Speed)*dt;  // ↳ Ergänzt frontTravel um Pace(wind.Speed)*dt
        cloudX+=wind.X*(.51f+.23f*wind.Speed)*dt;cloudZ+=wind.Z*(.51f+.23f*wind.Speed)*dt;  // ↳ Ergänzt cloudX um wind.X*(.51f+.23f*wind.Speed…
        hazeX+=wind.X*(.037f+.013f*wind.Speed)*dt;hazeZ+=wind.Z*(.037f+.013f*wind.Speed)*dt;  // ↳ Ergänzt hazeX um wind.X*(.037f+.013f*wind.Speed…
        RenderingServer.GlobalShaderParameterSet("bp_wind",new Vector4(wind.X,wind.Z,wind.Speed,time));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        RenderingServer.GlobalShaderParameterSet("bp_drift",Travel);  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        RenderingServer.GlobalShaderParameterSet("bp_clouds",new Vector4((float)cloudX,(float)cloudZ,(float)hazeX,(float)hazeZ));  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
        float fraction=(v.F.Date-1+(float)v.F.Minutes/1440)/v.F.Options.Length;  // ↳ Initialisiert fraction mit (v.F.Date-1+(float)v.F.Minutes/1440)/v.F…
        RenderingServer.GlobalShaderParameterSet("bp_season",new Vector4(v.F.Season,fraction,  // ↳ Ruft RenderingServer.GlobalShaderParameterSet auf
            v.SnowCover,v.F.Weather=="rain"?1:0));  // ↳ Übergibt v.SnowCover
        var climate=v.Climate;  // ↳ Initialisiert climate mit v.Climate
        int heading=Heading(wind);  // ↳ Initialisiert heading mit Heading(wind)
        bool rebuild=last!=climate||direction!=heading;  // ↳ Initialisiert rebuild mit last!=climate||direction!=heading
        sampling=rebuild||time>=next;  // ↳ Setzt sampling auf rebuild||time>=next
        if(!sampling)return;  // ↳ Beendet den Aufruf, falls !sampling
        next=time+.108f;  // ↳ Setzt next auf time+.108f
        finishes.Observe(v);  // ↳ Ruft finishes.Observe mit v auf
        Soak(v,climate);  // ↳ Ruft Soak auf
        if(rebuild){  // ↳ Führt den Zweig aus, wenn rebuild
            direction=heading;  // ↳ Setzt direction auf heading
            float angle=heading*MathF.Tau/Headings;  // ↳ Initialisiert angle mit heading*MathF.Tau/Headings
            // With the gust share of the day. Shelter, turn, gain and
            // eddies do not depend on it.
            var flow=new Wind(MathF.Cos(angle),MathF.Sin(angle),1,wind.Speed>0?wind.Gust/wind.Speed:1);  // ↳ Initialisiert flow mit ein neues Objekt vom Typ Wind
            CargoFlow=flow;  // ↳ Setzt CargoFlow auf flow
            int turned=0,jets=0,eddies=0;  // ↳ Legt turned, jets, eddies vom Typ int an
            for(int i=0;i<Span*Span;i++){  // ↳ Wiederholt den Schritt, solange i<Span*Span
                var p=new Cell(i%Span-36,i/Span-36);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
                var local=climate.WindAt(p,flow);  // ↳ Initialisiert local mit climate.WindAt(p,flow)
                Stream(climate,p,flow,local,currents.AsSpan(4*i,4));  // ↳ Ruft Stream auf
                cells[4*i]=(byte)(255*local.Shelter);  // ↳ Setzt cells[4*i] auf (byte)(255*local.Shelter)
                // The shader applies the turn to the continuous regional heading.
                float cos=flow.X*local.X+flow.Z*local.Z,sin=flow.X*local.Z-flow.Z*local.X;  // ↳ Legt cos, sin vom Typ float an
                air[4*i]=(byte)(128+MathF.Round(127*cos));  // ↳ Setzt air[4*i] auf (byte)(128+MathF.Round(127*cos))
                air[4*i+1]=(byte)(128+MathF.Round(127*sin));  // ↳ Setzt air[4*i+1] auf (byte)(128+MathF.Round(127*sin))
                air[4*i+2]=(byte)Math.Clamp(MathF.Round(127*local.Gain),1,255);  // ↳ Setzt air[4*i+2] auf (byte)Math.Clamp(MathF.Round(127*local…
                air[4*i+3]=(byte)MathF.Round(255*local.Turbulence);  // ↳ Setzt air[4*i+3] auf (byte)MathF.Round(255*local.Turbulence)
                if(cos<.985f)turned++;  // ↳ Erhöht turned um eins, falls cos<.985f
                if(local.Character==AirCharacter.Jet)jets++;  // ↳ Erhöht jets um eins, falls local.Character==AirCharacter.Jet
                if(local.Character==AirCharacter.Eddy)eddies++;  // ↳ Erhöht eddies um eins, falls local.Character==AirCharacter.Eddy
            }  // ↳ Ende von Zählschleife
            Pattern=(turned,jets,eddies);  // ↳ Setzt Pattern auf (turned,jets,eddies)
            using var turns=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,air);  // ↳ Initialisiert turns mit Image.CreateFromData(Span,Span,false,Image…
            Air().Update(turns);  // ↳ Ruft Air().Update mit turns auf
            using var velocity=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,currents);  // ↳ Initialisiert velocity mit Image.CreateFromData(Span,Span,false,Image…
            Currents().Update(velocity);  // ↳ Ruft Currents().Update mit velocity auf
            last=climate;  // ↳ Setzt last auf climate
            changed=true;  // ↳ Setzt changed auf true
        }  // ↳ Ende von Bedingung rebuild
        var picked=(v.Revision,v.GroundRevision,v.F.Day,v.F.Weather,v.SnowCover>0,v.S.Water.OpenGround);  // ↳ Initialisiert picked mit (v.Revision,v.GroundRevision,v.F.Day,v.F…
        if(picked!=pickedUp||rebuild){  // ↳ Führt den Zweig aus, wenn picked!=pickedUp||rebuild
            pickedUp=picked;  // ↳ Setzt pickedUp auf picked
            PickUp(v);  // ↳ Ruft PickUp mit v auf
        }  // ↳ Ende von Bedingung picked!=pickedUp||rebuild
        if(cover!=v.GroundRevision||rebuild){  // ↳ Führt den Zweig aus, wenn cover!=v.GroundRevision||rebuild
            for(int i=0;i<Span*Span;i++){  // ↳ Wiederholt den Schritt, solange i<Span*Span
                var layer=v.FloraAt(new(i%Span-36,i/Span-36));  // ↳ Initialisiert layer mit v.FloraAt(new(i%Span-36,i/Span-36))
                cells[4*i+2]=(byte)(178.5f*layer.Cover);  // ↳ Setzt cells[4*i+2] auf (byte)(178.5f*layer.Cover)
                cells[4*i+3]=(byte)(178.5f*layer.Bloom);  // ↳ Setzt cells[4*i+3] auf (byte)(178.5f*layer.Bloom)
                livingSoil[4*i]=(byte)layer.Moss;  // ↳ Setzt livingSoil[4*i] auf (byte)layer.Moss
                livingSoil[4*i+1]=(byte)layer.Litter;  // ↳ Setzt livingSoil[4*i+1] auf (byte)layer.Litter
                livingSoil[4*i+2]=(byte)layer.Humus;  // ↳ Setzt livingSoil[4*i+2] auf (byte)layer.Humus
                livingSoil[4*i+3]=(byte)layer.Tracks;  // ↳ Setzt livingSoil[4*i+3] auf (byte)layer.Tracks
            }  // ↳ Ende von Zählschleife
            using var ground=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,livingSoil);  // ↳ Initialisiert ground mit Image.CreateFromData(Span,Span,false,Image…
            Soil().Update(ground);  // ↳ Ruft Soil().Update mit ground auf
            cover=v.GroundRevision;  // ↳ Setzt cover auf v.GroundRevision
            changed=true;  // ↳ Setzt changed auf true
        }  // ↳ Ende von Bedingung cover!=v.GroundRevision||rebuild
        if(pressed.Count>0){  // ↳ Führt den Zweig aus, wenn pressed.Count>0
            foreach(int i in pressed){  // ↳ Verarbeitet jedes i aus pressed
                int amount=cells[i];  // ↳ Initialisiert amount mit cells[i]
                cells[i]=(byte)Math.Max(0,amount-(amount>151?17:10));  // ↳ Setzt cells[i] auf (byte)Math.Max(0,amount-(amount>151?17:10)…
                if(cells[i]==0)clear.Add(i);  // ↳ Ergänzt i in clear, falls cells[i]==0
            }  // ↳ Ende von Schleife über pressed
            foreach(int i in clear)pressed.Remove(i);  // ↳ Verarbeitet jedes i aus clear
            clear.Clear();changed=true;  // ↳ Leert clear
        }  // ↳ Ende von Bedingung pressed.Count>0
    }  // ↳ Ende von Begin

    internal static float Pace(float speed)=>1.53f+.53f*speed;  // ↳ Pace liefert 1.53f+.53f*speed

    // One texel of the stream for light things, the reading of the core at
    // the centre of the field: velocity along and across the regional
    // heading as a share of its speed, gust share and eddies. A wall has
    // no stream and B = 0.
    static void Stream(ClimateGrid climate,Cell p,Wind flow,LocalWind local,Span<byte> texel)  // ↳ Definiert die Aktion Stream
    {  // ↳ Beginn von Stream
        if(climate.Walled(p)){texel[0]=texel[1]=128;texel[2]=texel[3]=0;return;}  // ↳ Führt den Zweig aus, wenn climate.Walled(p)
        float rate=local.Speed/flow.Speed;  // ↳ Initialisiert rate mit local.Speed/flow.Speed
        float along=rate*(local.X*flow.X+local.Z*flow.Z),across=rate*(local.Z*flow.X-local.X*flow.Z);  // ↳ Legt along, across vom Typ float an
        texel[0]=(byte)Math.Clamp(128+MathF.Round(63*along),1,255);  // ↳ Setzt texel[0] auf (byte)Math.Clamp(128+MathF.Round(63*along)…
        texel[1]=(byte)Math.Clamp(128+MathF.Round(63*across),1,255);  // ↳ Setzt texel[1] auf (byte)Math.Clamp(128+MathF.Round(63*across…
        texel[2]=(byte)Math.Clamp(MathF.Round(255*local.Gust/flow.Speed/4),1,255);  // ↳ Setzt texel[2] auf (byte)Math.Clamp(MathF.Round(255*local…
        texel[3]=(byte)MathF.Round(255*local.Turbulence);  // ↳ Setzt texel[3] auf (byte)MathF.Round(255*local.Turbulence)
    }  // ↳ Ende von Stream

    // R: dust source of the day, G: ground height (−2.5 to 2.5 m), B: litter
    // lying open, A: blossom of the meadow. As the core reads them for the
    // wind map.
    void PickUp(Valley v)  // ↳ Definiert die Aktion PickUp
    {  // ↳ Beginn von PickUp
        var dust=v.DustSources();  // ↳ Initialisiert dust mit v.DustSources()
        var occupant=new Site?[Span*Span];  // ↳ Initialisiert occupant mit new Site?[Span*Span]
        for(int n=v.S.Sites.Count-1;n>=0;n--)  // ↳ Wiederholt den Schritt, solange n>=0
            foreach(var c in v.S.Sites[n].Cells())if(c.Inside)occupant[(c.Z+36)*Span+c.X+36]=v.S.Sites[n];  // ↳ Verarbeitet jedes c aus v.S.Sites[n].Cells()
        int loose=0,dusty=0;  // ↳ Legt loose, dusty vom Typ int an
        for(int i=0;i<Span*Span;i++){  // ↳ Wiederholt den Schritt, solange i<Span*Span
            var p=new Cell(i%Span-36,i/Span-36);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Cell
            var ground=v.FloraAt(p);  // ↳ Initialisiert ground mit v.FloraAt(p)
            var site=occupant[i];  // ↳ Initialisiert site mit occupant[i]
            int litter=site==null||!site.Solid?ground.Litter:0;  // ↳ Initialisiert litter mit je nach site==null||!site.Solid entweder ground.Litter oder 0
            sources[4*i]=dust[i];  // ↳ Setzt sources[4*i] auf dust[i]
            sources[4*i+1]=(byte)Math.Clamp(MathF.Round(255*((float)v.Elevation(p.X+.5,p.Z+.5)+2.5f)/5),0,255);  // ↳ Setzt sources[4*i+1] auf (byte)Math.Clamp(MathF.Round(255*((float)v…
            sources[4*i+2]=(byte)litter;  // ↳ Setzt sources[4*i+2] auf (byte)litter
            sources[4*i+3]=site==null?(byte)MathF.Round(255*Math.Min(1,ground.Bloom)):(byte)0;  // ↳ Setzt sources[4*i+3] auf je nach site==null entweder (byte)MathF.Round… oder (byte)0
            if(litter>=Valley.LitterSeen)loose++;  // ↳ Erhöht loose um eins, falls litter>=Valley.LitterSeen
            if(dust[i]>=3)dusty++;  // ↳ Erhöht dusty um eins, falls dust[i]>=3
        }  // ↳ Ende von Zählschleife
        LooseLeaves=loose;  // ↳ Setzt LooseLeaves auf loose
        DustFields=dusty;  // ↳ Setzt DustFields auf dusty
        Picks++;  // ↳ Erhöht Picks um eins
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,sources);  // ↳ Initialisiert map mit Image.CreateFromData(Span,Span,false,Image…
        Sources().Update(map);  // ↳ Ruft Sources().Update mit map auf
    }  // ↳ Ende von PickUp

    // The way of the cargo shader on the same bytes, for the checks: where
    // something released at (x,z) has gone after the open wind covered
    // `metres`.
    internal static bool Walled(byte[] texels,float x,float z)  // ↳ Definiert Walled mit Rückgabetyp bool
    {  // ↳ Beginn von Walled
        int cx=(int)MathF.Floor(x+36),cz=(int)MathF.Floor(z+36);  // ↳ Legt cx, cz vom Typ int an
        return (uint)cx<Span&&(uint)cz<Span&&texels[4*(cz*Span+cx)+2]==0;  // ↳ Liefert (uint)cx<Span&&(uint)cz<Span&&texels[4*…
    }  // ↳ Ende von Walled
    internal static (float X,float Z) StreamOf(byte[] texels,Wind flow,float x,float z)  // ↳ Definiert StreamOf mit Rückgabetyp (float X,float Z)
    {  // ↳ Beginn von StreamOf
        if(Walled(texels,x,z))return (0,0);  // ↳ Liefert (0,0), falls Walled(texels,x,z)
        float u=Math.Clamp(x,-35.5f,35.5f)+35.5f,w=Math.Clamp(z,-35.5f,35.5f)+35.5f;  // ↳ Legt u, w vom Typ float an
        int x0=(int)MathF.Floor(u),z0=(int)MathF.Floor(w);  // ↳ Legt x0, z0 vom Typ int an
        float tx=u-x0,tz=w-z0,along=0,across=0;  // ↳ Legt tx, tz, along, across vom Typ float an
        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
            int cx=Math.Min(x0+(k&1),Span-1),cz=Math.Min(z0+(k>>1),Span-1);  // ↳ Legt cx, cz vom Typ int an
            float weight=((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz);  // ↳ Initialisiert weight mit ((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz)
            along+=weight*(texels[4*(cz*Span+cx)]-128)/63f;  // ↳ Ergänzt along um weight*(texels[4*(cz*Span+cx)…
            across+=weight*(texels[4*(cz*Span+cx)+1]-128)/63f;  // ↳ Ergänzt across um weight*(texels[4*(cz*Span+cx)…
        }  // ↳ Ende von Zählschleife
        return (flow.X*along-flow.Z*across,flow.Z*along+flow.X*across);  // ↳ Liefert (flow.X*along-flow.Z*across,flow.Z*along…
    }  // ↳ Ende von StreamOf
    internal static (float X,float Z) Carried(byte[] texels,Wind flow,float x,float z,float metres)  // ↳ Definiert Carried mit Rückgabetyp (float X,float Z)
    {  // ↳ Beginn von Carried
        for(int i=0;i<16&&i<metres;i++){  // ↳ Wiederholt den Schritt, solange i<16&&i<metres
            float step=Math.Min(1,metres-i);  // ↳ Initialisiert step mit den kleineren Wert aus (1,metres-i)
            var a=StreamOf(texels,flow,x,z);  // ↳ Initialisiert a mit StreamOf(texels,flow,x,z)
            float mx=x+.5f*step*a.X,mz=z+.5f*step*a.Z;  // ↳ Legt mx, mz vom Typ float an
            var b=Walled(texels,mx,mz)?a:StreamOf(texels,flow,mx,mz);  // ↳ Initialisiert b mit je nach Walled(texels,mx,mz) entweder a oder StreamOf(texels…
            float nx=x+step*b.X,nz=z+step*b.Z;  // ↳ Legt nx, nz vom Typ float an
            if(Walled(texels,nx,nz)){  // ↳ Führt den Zweig aus, wenn Walled(texels,nx,nz)
                if(!Walled(texels,nx,z))nz=z;  // ↳ Setzt nz auf z, falls !Walled(texels,nx,z)
                else if(!Walled(texels,x,nz))nx=x;  // ↳ Sonst gilt die Bedingung !Walled(texels,x,nz)
                else{nx=x;nz=z;}  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Bedingung Walled(texels,nx,nz)
            x=nx;z=nz;  // ↳ Setzt x auf nx
        }  // ↳ Ende von Zählschleife
        return (x,z);  // ↳ Liefert (x,z)
    }  // ↳ Ende von Carried

    internal byte ContactAt(Cell c)=>cells[((c.Z+36)*Span+c.X+36)*4+1];  // ↳ Den gespeicherten Kontaktdruck einer Wiesenstelle für die Laufprobe lesen
    public void Touch(Vector3 point,float strength)  // ↳ Definiert die Aktion Touch
    {  // ↳ Beginn von Touch
        if(!sampling)return;  // ↳ Beendet den Aufruf, falls !sampling
        float u=point.X+35.5f,v=point.Z+35.5f;  // ↳ Legt u, v vom Typ float an
        int x=(int)MathF.Floor(u),z=(int)MathF.Floor(v);  // ↳ Legt x, z vom Typ int an
        for(int a=x;a<=x+1;a++)for(int b=z;b<=z+1;b++){  // ↳ Wiederholt den Schritt, solange a<=x+1
            if((uint)a>=Span||(uint)b>=Span)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)a>=Span||(uint)b>=Span
            int i=(b*Span+a)*4+1;  // ↳ Initialisiert i mit (b*Span+a)*4+1
            float d=(u-a)*(u-a)+(v-b)*(v-b);  // ↳ Initialisiert d mit (u-a)*(u-a)+(v-b)*(v-b)
            float pressure=strength*(1-Mathf.SmoothStep(.03f,1.27f,d));  // ↳ Initialisiert pressure mit strength*(1-Mathf.SmoothStep(.03f,1.27f,d)…
            if(pressure*255<=cells[i])continue;  // ↳ Wechselt zum nächsten Durchlauf, falls pressure*255<=cells[i]
            cells[i]=(byte)(255*pressure);  // ↳ Setzt cells[i] auf (byte)(255*pressure)
            pressed.Add(i);  // ↳ Ergänzt i in pressed
            changed=true;  // ↳ Setzt changed auf true
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von Touch

    // Each small patch stores a projected sole centre, yaw and landing time.
    // The outline is evaluated in metres directly on the terrain and paving
    // so it follows their relief without a second floating ground surface.
    const int TrackSize=Span*3;  // ↳ Initialisiert TrackSize mit Span*3
    static ImageTexture? imprints;  // ↳ Legt imprints vom Typ ImageTexture? an
    static ImageTexture Imprints(){  // ↳ Definiert Imprints mit Rückgabetyp ImageTexture
        if(imprints!=null)return imprints;  // ↳ Liefert imprints, falls imprints!=null
        using var img=Image.CreateEmpty(TrackSize,TrackSize,false,Image.Format.Rgbaf);  // ↳ Initialisiert img mit Image.CreateEmpty(TrackSize,TrackSize…
        img.Fill(new(0,0,0,0));  // ↳ Ruft img.Fill mit new(0,0,0,0) auf
        return imprints=ImageTexture.CreateFromImage(img);  // ↳ Liefert imprints=ImageTexture.CreateFromImage(img)
    }  // ↳ Ende von Imprints
    readonly byte[] bootMap=new byte[TrackSize*TrackSize*4*sizeof(float)];  // ↳ Initialisiert bootMap mit new byte[TrackSize*TrackSize*4*sizeof…
    bool stamped=true;  // ↳ Initialisiert stamped mit true
    internal int Impressions {get;private set;}  // ↳ Definiert die Eigenschaft Impressions vom Typ int
    public static void BindGround(ShaderMaterial material)  // ↳ Definiert die Aktion BindGround
    {  // ↳ Beginn von BindGround
        material.SetShaderParameter("tracks",Imprints());  // ↳ Ruft material.SetShaderParameter auf
        BindWater(material);  // ↳ Ruft BindWater mit material auf
    }  // ↳ Ende von BindGround
    // The meadow reads the same moisture per field as the ground below it.
    public static void BindWater(ShaderMaterial material)=>material.SetShaderParameter("ground_water",Water());  // ↳ BindWater liefert material.SetShaderParameter("ground_water"…

    // Moisture of the ground per field for the ground shader, as the core
    // keeps it. A new day, a rain or a new building refreshes it over a dozen
    // samples, so that the morning does not stall on the whole valley.
    static ImageTexture? water;  // ↳ Legt water vom Typ ImageTexture? an
    internal static ImageTexture Water()  // ↳ Definiert Water mit Rückgabetyp ImageTexture
    {  // ↳ Beginn von Water
        if(water!=null)return water;  // ↳ Liefert water, falls water!=null
        using var image=Image.CreateEmpty(Span,Span,false,Image.Format.R8);  // ↳ Initialisiert image mit Image.CreateEmpty(Span,Span,false,Image…
        image.Fill(new(.5f,.5f,.5f,1));  // ↳ Ruft image.Fill mit new(.5f,.5f,.5f,1) auf
        return water=ImageTexture.CreateFromImage(image);  // ↳ Liefert water=ImageTexture.CreateFromImage(image)
    }  // ↳ Ende von Water
    readonly byte[] wetness=new byte[Span*Span];  // ↳ Initialisiert wetness mit new byte[Span*Span]
    (ClimateGrid? Grid,string Weather,int Open,int Days) soaked;  // ↳ Legt soaked vom Typ (ClimateGrid? Grid,string Weather,int Open… an
    int soaking=-1;  // ↳ Initialisiert soaking mit -1
    internal bool Soaked=>soaking<0;  // ↳ Soaked liefert soaking<0
    internal byte Wetness(Cell c)=>wetness[(c.Z+36)*Span+c.X+36];  // ↳ Wetness liefert wetness[(c.Z+36)*Span+c.X+36]
    void Soak(Valley v,ClimateGrid climate)  // ↳ Definiert die Aktion Soak
    {  // ↳ Beginn von Soak
        var key=(climate,v.F.Weather,v.S.Water.OpenGround,v.DryDays);  // ↳ Initialisiert key mit (climate,v.F.Weather,v.S.Water.OpenGround…
        bool first=soaked.Grid==null;  // ↳ Initialisiert first mit soaked.Grid==null
        if(key!=soaked){soaked=key;soaking=0;}  // ↳ Führt den Zweig aus, wenn key!=soaked
        if(soaking<0)return;  // ↳ Beendet den Aufruf, falls soaking<0
        for(int end=first?Span*Span:Math.Min(Span*Span,soaking+6*Span);soaking<end;soaking++){  // ↳ Wiederholt den Schritt, solange soaking<end
            var c=new Cell(soaking%Span-36,soaking/Span-36);  // ↳ Initialisiert c mit ein neues Objekt vom Typ Cell
            wetness[soaking]=(byte)MathF.Round(2.55f*(v.GroundMoisture(c)??v.S.Water.OpenGround));  // ↳ Setzt wetness[soaking] auf (byte)MathF.Round(2.55f*(v.GroundMoisture…
        }  // ↳ Ende von Zählschleife
        if(soaking<Span*Span)return;  // ↳ Beendet den Aufruf, falls soaking<Span*Span
        soaking=-1;  // ↳ Setzt soaking auf -1
        using var image=Image.CreateFromData(Span,Span,false,Image.Format.R8,wetness);  // ↳ Initialisiert image mit Image.CreateFromData(Span,Span,false,Image…
        Water().Update(image);  // ↳ Ruft Water().Update mit image auf
    }  // ↳ Ende von Soak
    public void Print(Vector3 centre,Vector3 heading,float clock){  // ↳ Definiert die Aktion Print
        int Cell(float p)=>Mathf.FloorToInt((p+36)*3);  // ↳ Definiert die lokale Funktion Cell
        var prints=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,float>(bootMap.AsSpan());  // ↳ Initialisiert prints mit System.Runtime.InteropServices…
        float angle=MathF.Atan2(heading.X,heading.Z);  // ↳ Initialisiert angle mit MathF.Atan2(heading.X,heading.Z)
        for(int z=Cell(centre.Z-.16f);z<=Cell(centre.Z+.16f);z++)  // ↳ Wiederholt den Schritt, solange z<=Cell(centre.Z+.16f)
        for(int x=Cell(centre.X-.16f);x<=Cell(centre.X+.16f);x++){  // ↳ Wiederholt den Schritt, solange x<=Cell(centre.X+.16f)
            if((uint)x>=TrackSize||(uint)z>=TrackSize)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls (uint)x>=TrackSize||(uint)z>=TrackSize
            int p=(z*TrackSize+x)*4;  // ↳ Initialisiert p mit (z*TrackSize+x)*4
            prints[p]=centre.X;prints[p+1]=centre.Z;prints[p+2]=angle;prints[p+3]=clock+1;  // ↳ Setzt prints[p] auf centre.X
        }  // ↳ Ende von Zählschleife
        Impressions++;  // ↳ Erhöht Impressions um eins
        stamped=true;  // ↳ Setzt stamped auf true
    }  // ↳ Ende von Print
    void UploadSteps(){  // ↳ Definiert die Aktion UploadSteps
        if(!stamped)return;  // ↳ Beendet den Aufruf, falls !stamped
        using var map=Image.CreateFromData(TrackSize,TrackSize,false,Image.Format.Rgbaf,bootMap);  // ↳ Initialisiert map mit Image.CreateFromData(TrackSize,TrackSize…
        Imprints().Update(map);  // ↳ Ruft Imprints().Update mit map auf
        stamped=false;  // ↳ Setzt stamped auf false
    }  // ↳ Ende von UploadSteps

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
        """;  // ↳ Ergänzt das Feld Imprint

    public void End()  // ↳ Definiert die Aktion End
    {  // ↳ Beginn von End
        UploadSteps();  // ↳ Ruft UploadSteps auf
        if(!changed)return;  // ↳ Beendet den Aufruf, falls !changed
        using var map=Image.CreateFromData(Span,Span,false,Image.Format.Rgba8,cells);  // ↳ Initialisiert map mit Image.CreateFromData(Span,Span,false,Image…
        Map().Update(map);  // ↳ Ruft Map().Update mit map auf
        changed=false;  // ↳ Setzt changed auf false
    }  // ↳ Ende von End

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
        """;  // ↳ Ergänzt das Feld Code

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
        """;  // ↳ Ergänzt das Feld Cargo
}  // ↳ Ende von WindField

public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    readonly WindField windMap=new();  // ↳ Initialisiert windMap mit eine neue Instanz mit ()
    internal (int Turned,int Jets,int Eddies) AirPattern=>windMap.Pattern;  // ↳ AirPattern liefert windMap.Pattern
    internal WindField AirCargo=>windMap;  // ↳ AirCargo liefert windMap
}  // ↳ Ende von WorldView
