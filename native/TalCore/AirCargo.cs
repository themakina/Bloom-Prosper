using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The air between the cell centres of the wind map. (X,Z) is the mean motion
// and Gust the strongest push, both as a share of the regional speed. Churn
// is the share of eddies.
public readonly record struct AirStream(float X,float Z,float Gust,float Churn)  // ↳ Definiert den Datensatz AirStream
{  // ↳ Beginn von AirStream
    public float Rate=>Sqrt(X*X+Z*Z);  // ↳ Rate liefert Sqrt(X*X+Z*Z)
}  // ↳ Ende von AirStream

// Where the air has taken something light. Length is its way over the
// ground, Seconds the time it was under way.
public readonly record struct AirPath(float X,float Z,float Length,float Seconds)  // ↳ Definiert den Datensatz AirPath
{  // ↳ Beginn von AirPath
    public float Speed=>Seconds>0?Length/Seconds:0;  // ↳ Speed liefert je nach Seconds>0 entweder Length/Seconds oder 0
}  // ↳ Ende von AirPath

// What the air does with light things at one field. Litter and Dust are what
// lies there to be taken, Path is where ten seconds lead from its centre.
public readonly record struct AirCargo(LocalWind Air,AirPath Path,int Litter,float Dust,float Bloom)  // ↳ Definiert den Datensatz AirCargo
{  // ↳ Beginn von AirCargo
    public bool LeavesMove=>Litter>=Valley.LitterSeen&&Air.Gust>=ClimateGrid.LeafGust;  // ↳ LeavesMove liefert Litter>=Valley.LitterSeen&&Air.Gust>…
    public bool DustRises=>Dust>0&&Air.Gust>=ClimateGrid.DustGust;  // ↳ DustRises liefert Dust>0&&Air.Gust>=ClimateGrid.DustGust
    // The pocket behind a wall keeps what drifts in.
    public bool Trapped=>Air.Character==AirCharacter.Eddy||Path.Length<1&&Air.Shelter>=.35f;  // ↳ Trapped liefert Air.Character==AirCharacter.Eddy||Path…
}  // ↳ Ende von AirCargo

public sealed partial class ClimateGrid  // ↳ Definiert die Klasse ClimateGrid
{  // ↳ Beginn von ClimateGrid
    // Gusts at the site, as wind at 2 m like every reading of the wind map.
    // Dry leaves leave the ground in a fresh breeze, dry bare soil gives
    // off dust a little later: 4 on the Beaufort scale.
    public const float LeafGust=4.5f,DustGust=5.5f;  // ↳ Legt LeafGust, DustGust vom Typ float an

    // One reading per cell for the wind asked last. The night and the map
    // walk along the same streamlines many times.
    LocalWind[]? readings;  // ↳ Legt readings vom Typ LocalWind[]? an
    bool[]? read;  // ↳ Legt read vom Typ bool[]? an
    Wind readFor;  // ↳ Legt readFor vom Typ Wind an
    internal LocalWind Air(int cell,Wind wind)  // ↳ Definiert Air mit Rückgabetyp LocalWind
    {  // ↳ Beginn von Air
        if(readings==null||readFor!=wind){  // ↳ Führt den Zweig aus, wenn readings==null||readFor!=wind
            readings=new LocalWind[Side*Side];read=new bool[Side*Side];readFor=wind;  // ↳ Setzt readings auf new LocalWind[Side*Side]
        }  // ↳ Ende von Bedingung readings==null||readFor!=wind
        if(!read![cell]){readings[cell]=WindAt(Cell.At(cell),wind);read[cell]=true;}  // ↳ Führt den Zweig aus, wenn !read![cell]
        return readings[cell];  // ↳ Liefert readings[cell]
    }  // ↳ Ende von Air

    // The neighbouring field that the air of this one moves to. Where
    // nothing turns it by more than five degrees, the regional heading
    // holds exactly.
    internal (int X,int Z) Step(int cell,Wind wind)  // ↳ Definiert Step mit Rückgabetyp (int X,int Z)
    {  // ↳ Beginn von Step
        var local=Air(cell,wind);  // ↳ Initialisiert local mit Air(cell,wind)
        return local.X*wind.X+local.Z*wind.Z>.996f?((int)Round(wind.X),(int)Round(wind.Z)):  // ↳ Liefert je nach local.X*wind.X+local… entweder ((int)Round(wind… oder ((int)Round(local…
            ((int)Round(local.X),(int)Round(local.Z));  // ↳ Vervollständigt den Rückgabewert von Step
    }  // ↳ Ende von Step

    // No outdoor air: rooms and glasshouses.
    public bool Walled(Cell p)=>p.Inside&&Walled(p.Index);  // ↳ Walled liefert p.Inside&&Walled(p.Index)
    bool Walled(int cell)=>dense[cell]>=100&&top[cell]-baseHeight[cell]>.18f;  // ↳ Walled liefert dense[cell]>=100&&top[cell]-baseHeight…
    // Share of drifting leaves that an obstacle on this cell holds back.
    // Whatever stays below the knee lets them pass.
    internal float Catch(int cell)=>top[cell]-baseHeight[cell]<.3f?0:dense[cell]>=100?1:dense[cell]*.01f;  // ↳ Catch liefert je nach top[cell]-baseHeight[cell… entweder 0 oder dense[cell]>…
    internal bool Pool(int cell)=>water[cell]!=0;  // ↳ Pool liefert water[cell]!=0

    // Linear between the centres of four cells, exactly as a texture of the
    // same readings is filtered. Beyond the valley the regional wind blows.
    // Nothing drifts through a wall: a room has no part in the stream, and
    // towards its walls the motion fades.
    public AirStream Stream(float x,float z,Wind wind)  // ↳ Definiert Stream mit Rückgabetyp AirStream
    {  // ↳ Beginn von Stream
        if(wind.Speed<=0||float.IsNaN(x)||float.IsNaN(z))return default;  // ↳ Liefert default, falls wind.Speed<=0||float.IsNaN(x)||float…
        if(Max(Abs(x),Abs(z))>=Cell.Half)return new(wind.X,wind.Z,wind.Gust/wind.Speed,0);  // ↳ Liefert eine neue Instanz mit (wind.X,wind.Z,wind.Gust/wind.Speed,0), falls Max(Abs(x),Abs(z))>=Cell.Half
        if(Blocked(x,z))return default;  // ↳ Liefert default, falls Blocked(x,z)
        float u=x+Cell.Half-.5f,v=z+Cell.Half-.5f;  // ↳ Legt u, v vom Typ float an
        int x0=(int)Floor(u),z0=(int)Floor(v);  // ↳ Legt x0, z0 vom Typ int an
        float tx=u-x0,tz=v-z0,sx=0,sz=0,gust=0,churn=0;  // ↳ Legt tx, tz, sx, sz, gust, churn vom Typ float an
        for(int k=0;k<4;k++){  // ↳ Wiederholt den Schritt, solange k<4
            int cx=Math.Clamp(x0+(k&1),0,Side-1),cz=Math.Clamp(z0+(k>>1),0,Side-1);  // ↳ Legt cx, cz vom Typ int an
            if(Walled(cz*Side+cx))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Walled(cz*Side+cx)
            float weight=((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz);  // ↳ Initialisiert weight mit ((k&1)==0?1-tx:tx)*((k>>1)==0?1-tz:tz)
            var w=Air(cz*Side+cx,wind);  // ↳ Initialisiert w mit Air(cz*Side+cx,wind)
            float rate=weight*w.Speed/wind.Speed;  // ↳ Initialisiert rate mit weight*w.Speed/wind.Speed
            sx+=rate*w.X;sz+=rate*w.Z;gust+=weight*w.Gust/wind.Speed;churn+=weight*w.Turbulence;  // ↳ Ergänzt sx um rate*w.X
        }  // ↳ Ende von Zählschleife
        return new(sx,sz,gust,churn);  // ↳ Liefert eine neue Instanz mit (sx,sz,gust,churn)
    }  // ↳ Ende von Stream
    // Inside a room or a glasshouse.
    public bool Blocked(float x,float z)  // ↳ Blocked liefert Max(Abs(x),Abs(z))<Cell.Half&&Walled(((int…
        =>Max(Abs(x),Abs(z))<Cell.Half&&Walled(((int)Floor(z)+Cell.Half)*Side+(int)Floor(x)+Cell.Half);  // ↳ Bestimmt das Ergebnis aus Max(Abs(x),Abs(z))<Cell.Half&&Walled(((int…

    // Something light released at (x,z) follows the mean motion. One step
    // per metre that the open wind travels, each taken with the air found
    // half a step ahead. A steady stream keeps its lines at every speed, so
    // the path only depends on the stretch the wind has covered. No step
    // ends inside a wall: what meets one slides along it or stays in front.
    public const float DriftLimit=400;  // ↳ Initialisiert DriftLimit mit 400
    public AirPath Drift(float x,float z,Wind wind,float seconds,List<(float X,float Z)>? trail=null)  // ↳ Definiert Drift mit Rückgabetyp AirPath
    {  // ↳ Beginn von Drift
        if(float.IsNaN(seconds)||seconds<0||wind.Speed*seconds>DriftLimit)throw new ArgumentOutOfRangeException(nameof(seconds));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls float.IsNaN(seconds)||seconds<0||wind…
        float metres=wind.Speed*seconds,length=0;  // ↳ Legt metres, length vom Typ float an
        trail?.Add((x,z));  // ↳ Setzt Drift fort
        for(int done=0;done<metres;done++){  // ↳ Wiederholt den Schritt, solange done<metres
            float step=Min(1,metres-done);  // ↳ Initialisiert step mit Min(1,metres-done)
            var a=Stream(x,z,wind);  // ↳ Initialisiert a mit Stream(x,z,wind)
            float mx=x+.5f*step*a.X,mz=z+.5f*step*a.Z;  // ↳ Legt mx, mz vom Typ float an
            var b=Blocked(mx,mz)?a:Stream(mx,mz,wind);  // ↳ Initialisiert b mit je nach Blocked(mx,mz) entweder a oder Stream(mx,mz,wind…
            float nx=x+step*b.X,nz=z+step*b.Z;  // ↳ Legt nx, nz vom Typ float an
            if(Blocked(nx,nz)){  // ↳ Führt den Zweig aus, wenn Blocked(nx,nz)
                if(!Blocked(nx,z))nz=z;  // ↳ Setzt nz auf z, falls !Blocked(nx,z)
                else if(!Blocked(x,nz))nx=x;  // ↳ Sonst gilt die Bedingung !Blocked(x,nz)
                else{nx=x;nz=z;}  // ↳ Führt den Alternativzweig aus
            }  // ↳ Ende von Bedingung Blocked(nx,nz)
            length+=Sqrt((nx-x)*(nx-x)+(nz-z)*(nz-z));  // ↳ Ergänzt length um Sqrt((nx-x)*(nx-x)+(nz-z)*…
            x=nx;z=nz;  // ↳ Setzt x auf nx
            trail?.Add((x,z));  // ↳ Setzt Drift fort
        }  // ↳ Ende von Zählschleife
        return new(x,z,length,seconds);  // ↳ Liefert eine neue Instanz mit (x,z,length,seconds)
    }  // ↳ Ende von Drift
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    // From this much litter on a square metre leaves are seen lying about.
    public const int LitterSeen=8;  // ↳ Initialisiert LitterSeen mit 8

    // Rain, snow, mist and snow on the ground bind all dust.
    internal bool DustWeather=>F.Weather is not ("rain" or "snow" or "mist")&&SnowCover<=0;  // ↳ DustWeather liefert F.Weather is not ("rain" or "snow" or…

    // How dry open ground is at its place: wet from 80 % moisture, as dry as
    // it gets at 20 %. In the sun and wind it dries a day or two before the
    // ground in a hollow, in the shade or behind a wall.
    static float DryShare(int moisture)=>Math.Clamp((80-moisture)/60f,0,1);  // ↳ DryShare liefert den begrenzten Wert aus ((80-moisture)/60f,0,1)
    public float DrynessAt(Cell p)=>GroundMoisture(p) is int m?DryShare(m):0;  // ↳ DrynessAt liefert je nach GroundMoisture(p) is int… entweder DryShare(m) oder 0

    // Bare ground only. Gravel paths wear open under feet and wheels, a
    // trodden meadow shows its soil, a bed gives dust while its own soil is
    // dry and the crop has not closed over it. Paving, roofs and water none.
    float BareGround(Site? site,Cell p)  // ↳ Definiert BareGround mit Rückgabetyp float
    {  // ↳ Beginn von BareGround
        if(site==null)return Math.Clamp((FloraAt(p).Tracks-40)/160f,0,1);  // ↳ Liefert den begrenzten Wert aus ((FloraAt(p).Tracks-40)/160f,0,1), falls site==null
        if(site.Kind=="path")return site.Pavers?0:.45f+.55f*FloraAt(p).Tracks/255f;  // ↳ Liefert je nach site.Pavers entweder 0 oder .45f+.55f*FloraAt…, falls site.Kind=="path"
        if(site.Kind!="bed"||F.Find(site.Id) is not {} bed)return 0;  // ↳ Liefert 0, falls site.Kind!="bed"||F.Find(site.Id) is not…
        float open=bed.Crop==""||bed.Age==0?1:bed.Age*2<bed.Definition.Days?.7f:.25f;  // ↳ Initialisiert open mit je nach bed.Crop==""||bed.Age==0 entweder 1 oder bed.Age*2<bed…
        return open*Math.Clamp((40-Game.Moisture(bed))/30f,0,1);  // ↳ Liefert open*Math.Clamp((40-Game.Moisture(bed)…
    }  // ↳ Ende von BareGround
    // A bed answers with its own soil, other ground with how dry it is at
    // its place.
    public float DustAt(Cell p)  // ↳ Definiert DustAt mit Rückgabetyp float
    {  // ↳ Beginn von DustAt
        if(!p.Inside||!DustWeather)return 0;  // ↳ Liefert 0, falls !p.Inside||!DustWeather
        var site=At(p);  // ↳ Initialisiert site mit At(p)
        float bare=BareGround(site,p);  // ↳ Initialisiert bare mit BareGround(site,p)
        return bare<=0?0:site?.Kind=="bed"?bare:bare*DrynessAt(p);  // ↳ Liefert je nach bare<=0 entweder 0 oder site?.Kind=…
    }  // ↳ Ende von DustAt
    // The whole valley at once, 255 for the dustiest ground: DustAt of
    // every field in one pass.
    public byte[] DustSources()  // ↳ Definiert DustSources mit Rückgabetyp byte[]
    {  // ↳ Beginn von DustSources
        var dust=new byte[Cell.Count];  // ↳ Initialisiert dust mit new byte[Cell.Count]
        if(!DustWeather)return dust;  // ↳ Liefert dust, falls !DustWeather
        var grid=Climate;  // ↳ Initialisiert grid mit Climate
        float Dry(Cell c){float rate=grid.Drying(c);return float.IsNaN(rate)?0:DryShare(OpenMoisture(rate));}  // ↳ Definiert die lokale Funktion Dry
        static byte Share(float dust)=>(byte)Round(255*dust);  // ↳ Definiert die lokale Funktion Share
        if(Diary.Nature?.Land is {} land)  // ↳ Führt den Zweig aus, wenn Diary.Nature?.Land is {} land
            for(int i=0;i<dust.Length;i++)  // ↳ Wiederholt den Schritt, solange i<dust.Length
                if(land.Tracks[i]>40)dust[i]=Share(Math.Clamp((land.Tracks[i]-40)/160f,0,1)*Dry(Cell.At(i)));  // ↳ Setzt dust[i] auf Share(Math.Clamp((land.Tracks[i]-40)/160f…, falls land.Tracks[i]>40
        // Backwards, so that a field shared by two angled sites belongs to
        // the one that At() finds.
        for(int n=S.Sites.Count-1;n>=0;n--){  // ↳ Wiederholt den Schritt, solange n>=0
            var site=S.Sites[n];  // ↳ Initialisiert site mit S.Sites[n]
            bool open=site.Kind is "path" or "bed";  // ↳ Initialisiert open mit site.Kind is "path" or "bed"
            foreach(var c in site.Cells()){  // ↳ Verarbeitet jedes c aus site.Cells()
                if(!c.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !c.Inside
                float bare=open?BareGround(site,c):0;  // ↳ Initialisiert bare mit je nach open entweder BareGround(site,c… oder 0
                dust[c.Index]=bare<=0?(byte)0:Share(site.Kind=="bed"?bare:bare*Dry(c));  // ↳ Setzt dust[c.Index] auf je nach bare<=0 entweder (byte)0 oder Share(site.Kind=…
            }  // ↳ Ende von Schleife über site.Cells()
        }  // ↳ Ende von Zählschleife
        return dust;  // ↳ Liefert dust
    }  // ↳ Ende von DustSources

    // Reading for the wind map: the air of this field, where it leads within
    // ten seconds and what it finds to take along.
    public AirCargo CargoAt(Cell p,Wind wind)  // ↳ Definiert CargoAt mit Rückgabetyp AirCargo
    {  // ↳ Beginn von CargoAt
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !p.Inside
        var grid=Climate;  // ↳ Initialisiert grid mit Climate
        var ground=FloraAt(p);  // ↳ Initialisiert ground mit FloraAt(p)
        var site=At(p);  // ↳ Initialisiert site mit At(p)
        bool open=site==null||!site.Solid;  // ↳ Initialisiert open mit site==null||!site.Solid
        return new(grid.Air(p.Index,wind),grid.Drift(p.X+.5f,p.Z+.5f,wind,10),  // ↳ Liefert eine neue Instanz mit (grid.Air(p.Index,wind),grid.Drift(p.X+.5f…
            open?ground.Litter:0,DustAt(p),site==null?ground.Bloom:0);  // ↳ Übergibt open?ground.Litter:0
    }  // ↳ Ende von CargoAt

    // Fallen leaves and clippings travel with the air of each place. A gust
    // above the threshold lifts a share of what lies on a field and carries
    // it along the local stream, the further the stronger it blows. Where
    // the air lets go, in a lee or in the pocket behind a house, they come
    // to rest and turn into humus there. A wall stops them at its foot.
    // Hedges, fences and standing crops drop the share they screen in front
    // of them. Paving and beds are swept clean on the way. Leaves that
    // reach an own pond float there (BP-047.06). Leaves on other water or
    // beyond the own land are gone.
    internal int LeafDrift(Wind flow,int strength,bool wet)  // ↳ Definiert LeafDrift mit Rückgabetyp int
    {  // ↳ Beginn von LeafDrift
        if(Diary.Nature?.Land is not {} land||strength<=0||flow.Speed<=0)return 0;  // ↳ Liefert 0, falls Diary.Nature?.Land is not {}…
        // Nothing comes to rest on a building, a bed, paving or in a doorway.
        var taken=new bool[Cell.Count];  // ↳ Initialisiert taken mit new bool[Cell.Count]
        foreach(var site in S.Sites){  // ↳ Verarbeitet jedes site aus S.Sites
            if(site.Kind!="path"||site.Pavers)foreach(var c in site.Cells())if(c.Inside)taken[c.Index]=true;  // ↳ Führt den Zweig aus, wenn site.Kind!="path"||site.Pavers
            if(site.Entrance&&site.Door.Inside)taken[site.Door.Index]=true;  // ↳ Setzt taken[site.Door.Index] auf true, falls site.Entrance&&site.Door.Inside
        }  // ↳ Ende von Schleife über S.Sites
        var owned=new bool[Cell.Count];  // ↳ Initialisiert owned mit new bool[Cell.Count]
        var own=new List<int>();  // ↳ Initialisiert own mit ein neues Objekt vom Typ List<int>
        foreach(var plot in S.Land){  // ↳ Verarbeitet jedes plot aus S.Land
            if(plot.Owner!=0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls plot.Owner!=0
            int left=plot.Key.X*24-12,north=plot.Key.Z*24-12;  // ↳ Legt left, north vom Typ int an
            for(int z=north;z<north+24;z++)for(int x=left;x<left+24;x++){  // ↳ Wiederholt den Schritt, solange z<north+24
                int i=new Cell(x,z).Index;  // ↳ Initialisiert i mit new Cell(x,z).Index
                owned[i]=true;  // ↳ Setzt owned[i] auf true
                if(!taken[i]&&land.Litter[i]!=0)own.Add(i);  // ↳ Ergänzt i in own, falls !taken[i]&&land.Litter[i]!=0
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Schleife über S.Land
        if(own.Count==0)return 0;  // ↳ Liefert 0, falls own.Count==0
        var grid=Climate;  // ↳ Initialisiert grid mit Climate
        float Lift(int i)=>Math.Clamp((grid.Air(i,flow).Gust-ClimateGrid.LeafGust)/ClimateGrid.LeafGust,0,1);  // ↳ Definiert die lokale Funktion Lift
        float share=Min(.9f,.3f*strength)*(wet?.4f:1);  // ↳ Initialisiert share mit Min(.9f,.3f*strength)*(wet?.4f:1)
        var before=(byte[])land.Litter.Clone();  // ↳ Initialisiert before mit (byte[])land.Litter.Clone()
        int moved=0;  // ↳ Initialisiert moved mit 0
        foreach(int i in own){  // ↳ Verarbeitet jedes i aus own
            float lift=Lift(i);  // ↳ Initialisiert lift mit Lift(i)
            int load=(int)(before[i]*lift*share);  // ↳ Initialisiert load mit (int)(before[i]*lift*share)
            if(load==0)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls load==0
            void Drop(int cell,int amount){  // ↳ Definiert die lokale Funktion Drop
                int room=cell==i?0:Math.Min(amount,255-land.Litter[cell]);  // ↳ Initialisiert room mit je nach cell==i entweder 0 oder Math.Min(amount…
                land.Litter[cell]=(byte)(land.Litter[cell]+room);land.Litter[i]=(byte)(land.Litter[i]-room);  // ↳ Setzt land.Litter[cell] auf (byte)(land.Litter[cell]+room)
                moved+=room;  // ↳ Ergänzt moved um room
            }  // ↳ Ende von Drop
            var at=Cell.At(i);  // ↳ Initialisiert at mit Cell.At(i)
            int rest=i,reach=3+(int)(9*lift);  // ↳ Legt rest, reach vom Typ int an
            bool gone=false;  // ↳ Initialisiert gone mit false
            for(int leg=0;leg<reach&&load>0;leg++){  // ↳ Wiederholt den Schritt, solange leg<reach&&load>0
                var (dx,dz)=grid.Step(at.Index,flow);  // ↳ Setzt var (dx,dz) auf grid.Step(at.Index,flow)
                var next=at.Offset(dx,dz);  // ↳ Initialisiert next mit at.Offset(dx,dz)
                if(!next.Inside||!owned[next.Index]||grid.Pool(next.Index)){  // ↳ Laub verlässt das eigene Land oder erreicht Wasser.
                    if(next.Inside&&grid.Pool(next.Index))LeafOnPond(next.Index,load,flow);  // ↳ Ein eigener Teich nimmt das Laub auf (BP-047.06), der Dorfsee nicht.
                    gone=true;break;  // ↳ Vom Ursprungsfeld ist es in jedem Fall fort.
                }  // ↳ Ende von Bedingung Wasser oder fremdes Land
                int j=next.Index;  // ↳ Initialisiert j mit next.Index
                float held=grid.Catch(j);  // ↳ Initialisiert held mit grid.Catch(j)
                if(held>=1)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls held>=1
                int kept=(int)(load*held);  // ↳ Initialisiert kept mit (int)(load*held)
                Drop(rest,kept);load-=kept;  // ↳ Ruft Drop auf
                at=next;  // ↳ Setzt at auf next
                if(!taken[j])rest=j;  // ↳ Setzt rest auf j, falls !taken[j]
                if(Lift(j)<=0)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls Lift(j)<=0
            }  // ↳ Ende von Zählschleife
            if(gone){land.Litter[i]=(byte)(land.Litter[i]-load);moved+=load;}  // ↳ Führt den Zweig aus, wenn gone
            else Drop(rest,load);  // ↳ Führt den Alternativzweig aus
        }  // ↳ Ende von Schleife über own
        return moved;  // ↳ Liefert moved
    }  // ↳ Ende von LeafDrift
}  // ↳ Ende von Valley
