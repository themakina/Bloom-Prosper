using Bloom;  // ↳ Importiert Bloom
using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

// The game uses a compressed calendar at 51° north. All directions are in
// world space (+X east, +Z south), independent of the camera and quality level.
public readonly record struct SunPosition(float Year,float Height,float Azimuth,float Hours)  // ↳ Definiert den Datensatz SunPosition
{  // ↳ Beginn von SunPosition
    public static SunPosition At(int season,int date,int length,float hour)  // ↳ Definiert At mit Rückgabetyp SunPosition
    {  // ↳ Beginn von At
        float year=(season+(date-1f+hour/24)/Max(1,length))*.25f;  // ↳ Initialisiert year mit (season+(date-1f+hour/24)/Max(1,length))*…
        const float lat=51*PI/180;  // ↳ Initialisiert lat mit 51*PI/180
        float dec=.4091f*Sin(Tau*year),meridian=(hour-12.05f)*PI/12;  // ↳ Legt dec, meridian vom Typ float an
        float height=Sin(lat)*Sin(dec)+Cos(lat)*Cos(dec)*Cos(meridian);  // ↳ Initialisiert height mit Sin(lat)*Sin(dec)+Cos(lat)*Cos(dec)*Cos…
        float azimuth=Atan2(-Sin(meridian),Sin(lat)*Cos(meridian)-Cos(lat)*Tan(dec));  // ↳ Initialisiert azimuth mit Atan2(-Sin(meridian),Sin(lat)*Cos(meridian…
        return new(year,height,azimuth,24/PI*Acos(Math.Clamp(-Tan(lat)*Tan(dec),-1,1)));  // ↳ Liefert eine neue Instanz mit (year,height,azimuth,24/PI*Acos(Math.Clamp…
    }  // ↳ Ende von At
}  // ↳ Ende von SunPosition

public readonly record struct Wind(float X,float Z,float Speed,float Gust)  // ↳ Definiert den Datensatz Wind
{  // ↳ Beginn von Wind
    // Stable integer mixing avoids changing the farm's weather random stream.
    public static float Noise(uint seed,int x,int z,int day=0)  // ↳ Definiert Noise mit Rückgabetyp float
    {  // ↳ Beginn von Noise
        unchecked{  // ↳ Setzt Noise fort
            uint h=seed^((uint)x*0x9e3779b9u)^((uint)z*0x8da6b343u)^((uint)day*0x6c8e9cf5u);  // ↳ Initialisiert h mit seed^((uint)x*0x9e3779b9u)^((uint…
            h^=h>>16;h*=0x7feb352du;h^=h>>15;h*=0x846ca68bu;h^=h>>16;  // ↳ Aktualisiert h über ^= mit h>>16
            return (h>>8)*(1f/16777216);  // ↳ Liefert (h>>8)*(1f/16777216)
        }  // ↳ Ende von Noise
    }  // ↳ Ende von Noise

    public static Wind At(uint seed,int day,string weather,float hour)  // ↳ Definiert At mit Rückgabetyp Wind
    {  // ↳ Beginn von At
        float time=day+hour/24f;  // ↳ Initialisiert time mit day+hour/24f
        float phase=Noise(seed,7,19)*Tau;  // ↳ Initialisiert phase mit Noise(seed,7,19)*Tau
        float angle=1.1f+phase+.97f*Sin(.71f*time+phase)+.38f*Sin(time*4.83f)+.19f*Sin(time*12.73f-phase);  // ↳ Initialisiert angle mit 1.1f+phase+.97f*Sin(.71f*time+phase)+…
        float baseSpeed=weather switch{"rain"=>7.9f,"snow"=>5.7f,"mist"=>.91f,"cloud"=>4.32f,_=>2.54f};  // ↳ Initialisiert baseSpeed mit den passenden Fall für weather
        float speed=baseSpeed*(.57f+.64f*Noise(seed,2,7,day)+.17f*Sin(time*11+phase)+.071f*Sin(time*28.1f));  // ↳ Initialisiert speed mit baseSpeed*(.57f+.64f*Noise(seed,2,7,day)+…
        return new(Cos(angle),Sin(angle),speed,speed*(1.22f+.65f*Noise(seed,day,3)));  // ↳ Liefert eine neue Instanz mit (Cos(angle),Sin(angle),speed,speed*(1.22f+…
    }  // ↳ Ende von At

    // Air travels along (X,Z). The compass names its origin, clockwise from north.
    public int FromDegrees=>((int)Round(Atan2(-X,Z)*180/PI)+360)%360;  // ↳ FromDegrees liefert ((int)Round(Atan2(-X,Z)*180/PI)+360)%360
    public string FromCompass=>Compass(FromDegrees);  // ↳ FromCompass liefert Compass(FromDegrees)
    public static string Compass(int degrees)=>((degrees+22)/45%8) switch{  // ↳ Compass liefert den passenden Fall für ((degrees+22)/45%8)
        0=>"N",1=>"NO",2=>"O",3=>"SO",4=>"S",5=>"SW",6=>"W",_=>"NW"};  // ↳ Für 0 gilt "N"

    public int Sector=>((int)Round(Atan2(Z,X)*8/PI)+16)%16;  // ↳ Sector liefert ((int)Round(Atan2(Z,X)*8/PI)+16)%16
    public static Wind InSector(int sector)=>new(Cos(sector*PI/8),Sin(sector*PI/8),1,1);  // ↳ InSector liefert eine neue Instanz mit (Cos(sector*PI/8),Sin(sector*PI/8),1,1)
}  // ↳ Ende von Wind

public enum SoilKind { Lehm, Sand, Humus, Ton }  // ↳ Definiert die Aufzählung SoilKind

public readonly record struct LocalClimate(float SunHours,float DayLength,float Temperature,float GroundTemperature,  // ↳ Definiert den Datensatz LocalClimate
    float Humidity,float Evaporation,float Breeze,float Gust,float Shelter,float Slope,  // ↳ Übernimmt Humidity vom Typ float
    bool Glass,SoilKind Ground,float Shade,float Rain,float Height,float ToLightX,float ToLightZ)  // ↳ Übernimmt Glass vom Typ bool
{  // ↳ Beginn von LocalClimate
    public string SoilName=>Ground switch{SoilKind.Sand=>"Sand",SoilKind.Humus=>"Humus",SoilKind.Ton=>"Ton",_=>"Lehm"};  // ↳ SoilName liefert den passenden Fall für Ground
}  // ↳ Ende von LocalClimate

// The scene, the field inspector and the daily simulation sample one and the
// same obstacle grid. Only the small footprint around a parcel is inspected.
public sealed partial class ClimateGrid  // ↳ Definiert die Klasse ClimateGrid
{  // ↳ Beginn von ClimateGrid
    const int Side=72;  // ↳ Initialisiert Side mit 72
    readonly float[] baseHeight=new float[Side*Side],top=new float[Side*Side];  // ↳ Legt baseHeight, top vom Typ float[] an
    readonly byte[] water=new byte[Side*Side],sealedGround=new byte[Side*Side];  // ↳ Legt water, sealedGround vom Typ byte[] an
    readonly int[] owner=new int[Side*Side];  // ↳ Initialisiert owner mit new int[Side*Side]
    readonly Valley farm;  // ↳ Legt farm vom Typ Valley an
    readonly int day;  // ↳ Legt day vom Typ int an
    readonly WayMap map;  // ↳ Legt map vom Typ WayMap an
    readonly Relief? relief;  // ↳ Legt relief vom Typ Relief? an
    internal bool OpenGround(Cell p)=>owner[p.Index]<=0;  // ↳ OpenGround liefert owner[p.Index]<=0
    internal bool Current(Valley v)=>map==v.Map&&day==v.F.Day&&v.S.Terrain==relief;  // ↳ Current liefert map==v.Map&&day==v.F.Day&&v.S.Terrain=…

    internal ClimateGrid(Valley v)  // ↳ Initialisiert eine Instanz von ClimateGrid
    {  // ↳ Beginn von ClimateGrid
        farm=v;day=v.F.Day;map=v.Map;relief=v.S.Terrain;  // ↳ Setzt farm auf v
        for(int i=0;i<top.Length;i++){  // ↳ Wiederholt den Schritt, solange i<top.Length
            var p=Cell.At(i);  // ↳ Initialisiert p mit Cell.At(i)
            baseHeight[i]=top[i]=(float)v.Elevation(p.X+.5,p.Z+.5);  // ↳ Setzt baseHeight[i] auf top[i]=(float)v.Elevation(p.X+.5,p.Z+.5)
        }  // ↳ Ende von Zählschleife
        if(v.Diary.Nature?.Land is {} cover){  // ↳ Führt den Zweig aus, wenn v.Diary.Nature?.Land is {} cover
            for(int i=0;i<top.Length;i++){  // ↳ Wiederholt den Schritt, solange i<top.Length
                if(cover.Wood[i]<10)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls cover.Wood[i]<10
                top[i]+=Vegetation.BrushHeight(cover.Wood[i]);  // ↳ Ergänzt top[i] um Vegetation.BrushHeight(cover…
                owner[i]=-1;dense[i]=Brush;  // ↳ Setzt owner[i] auf -1
            }  // ↳ Ende von Zählschleife
        }  // ↳ Ende von Bedingung v.Diary.Nature?.Land is {} cover
        var crops=v.F.Tiles.ToDictionary(t=>t.Id);  // ↳ Initialisiert crops mit v.F.Tiles.ToDictionary(t=>t.Id)
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            float h=site.Kind switch{  // ↳ Initialisiert h mit den passenden Fall für site.Kind
                "wood"=>6.15f,"apple"=>1.18f+(v.Fruit(site.Id)?.Stage??0)*1.19f,  // ↳ Für "wood" gilt 6.15f
                "house"=>5.28f,"inn"=>6.72f,"hut"=>3.68f,"shed"=>3.13f,  // ↳ Für "house" gilt 5.28f
                "glass"=>2.51f,"kitchen"=>3.36f,"coop"=>1.97f,"fence"=>1.27f,  // ↳ Für "glass" gilt 2.51f
                "terrace"=>2.38f,"pump"=>1.63f,"market"=>3.05f,"stand"=>2.26f,"border"=>.85f,  // ↳ Für "terrace" gilt 2.38f
                "yard"=>1.04f,"pot"=>.68f,"well"=>.94f,_=>0  // ↳ Für "yard" gilt 1.04f
            };  // ↳ Ende von Schleife über v.S.Sites
            if(site.Kind=="apple"&&v.SincePruning(site.Id) is >=0 and <6 and var after)  // ↳ Multipliziert h mit .78f+after*.036f, falls site.Kind=="apple"&&v.SincePruning(site…
                h*=.78f+after*.036f;  // ↳ Multipliziert h mit .78f+after*.036f
            if(site.Kind=="bed"&&crops.GetValueOrDefault(site.Id) is {Crop.Length:>0} t)  // ↳ Setzt h auf Valley.Atlas.Profiles[t.Crop].Height*…, falls site.Kind=="bed"&&crops…
                h=Valley.Atlas.Profiles[t.Crop].Height*.01f*t.Age/Max(1,t.Definition.Days);  // ↳ Setzt h auf Valley.Atlas.Profiles[t.Crop].Height*…
            byte density=site.Kind=="bed"?Crop:Density(site.Kind);  // ↳ Initialisiert density mit je nach site.Kind=="bed" entweder Crop oder Density(site.Kind…
            foreach(var c in site.Cells()){  // ↳ Verarbeitet jedes c aus site.Cells()
                if(site.Kind=="apple"&&site.Pivot!=null&&c!=site.At)continue;  // ↳ Die Krone gehört zu einem einzigen Stamm, auch an der Grenze mehrerer Felder.
                if(!c.Inside)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !c.Inside
                int i=c.Index;  // ↳ Initialisiert i mit c.Index
                top[i]=baseHeight[i]+h;owner[i]=site.Id;dense[i]=density;  // ↳ Setzt top[i] auf baseHeight[i]+h
                if(site.Kind is "lake" or "pond")water[i]=1;  // ↳ Setzt water[i] auf 1, falls site.Kind is "lake" or "pond"
                if(site.Pavers||site.Kind is "house" or "hut" or "inn" or "shed" or "kitchen" or "market")  // ↳ Setzt sealedGround[i] auf 1, falls site.Pavers||site.Kind is "house" or…
                    sealedGround[i]=1;  // ↳ Setzt sealedGround[i] auf 1
            }  // ↳ Ende von Schleife über site.Cells()
        }  // ↳ Ende von Schleife über v.S.Sites
        Crowns(v);  // ↳ Ruft Crowns mit v auf
    }  // ↳ Ende von ClimateGrid

    // Every tested spot on the farm shares one solar path. A new grid is
    // created on day change, and a change of calendar invalidates the path.
    readonly record struct Ray(float X,float Z,float Rise,bool Low)  // ↳ Definiert den Datensatz Ray
    {  // ↳ Beginn von Ray
        public Ray(SunPosition sun):this(Sin(sun.Azimuth),Cos(sun.Azimuth),  // ↳ Initialisiert eine Instanz von Ray
            sun.Height/Sqrt(Max(.001f,1-sun.Height*sun.Height)),sun.Height<.02f){}  // ↳ Übergibt sun.Height/Sqrt(Max(.001f,1-sun.Height*sun…
    }  // ↳ Ende von Ray
    const int Steps=9;  // ↳ Initialisiert Steps mit 9
    readonly Ray[] sunlight=new Ray[Steps];  // ↳ Initialisiert sunlight mit new Ray[Steps]
    SunPosition noon;  // ↳ Legt noon vom Typ SunPosition an
    (int Season,int Date,int Length) sampled;  // ↳ Legt sampled vom Typ (int Season,int Date,int Length) an
    void SampleSun(int season,int date,int length)  // ↳ Definiert die Aktion SampleSun
    {  // ↳ Beginn von SampleSun
        if(sampled==(season,date,length))return;  // ↳ Beendet den Aufruf, falls sampled==(season,date,length)
        sampled=(season,date,length);  // ↳ Setzt sampled auf (season,date,length)
        noon=SunPosition.At(season,date,length,12);  // ↳ Setzt noon auf SunPosition.At(season,date,length,12)
        for(int i=0;i<Steps;i++){  // ↳ Wiederholt den Schritt, solange i<Steps
            float at=12.05f+((i+.5f)/Steps-.5f)*noon.Hours;  // ↳ Initialisiert at mit 12.05f+((i+.5f)/Steps-.5f)*noon.Hours
            sunlight[i]=new(SunPosition.At(season,date,length,at));  // ↳ Setzt sunlight[i] auf eine neue Instanz mit (SunPosition.At(season,date,length,at))
        }  // ↳ Ende von Zählschleife
    }  // ↳ Ende von SampleSun

    public bool Shaded(Cell p,SunPosition sun,int ignore=0)=>Shaded(p,new Ray(sun),ignore);  // ↳ Shaded liefert Shaded(p,new Ray(sun),ignore)

    bool Shaded(Cell p,Ray ray,int ignore)  // ↳ Definiert Shaded mit Rückgabetyp bool
    {  // ↳ Beginn von Shaded
        if(!p.Inside||ray.Low)return true;  // ↳ Liefert true, falls !p.Inside||ray.Low
        float dx=ray.X,dz=ray.Z,h=baseHeight[p.Index]+.18f,rise=ray.Rise;  // ↳ Legt dx, dz, h, rise vom Typ float an
        for(int i=1;i<=19;i++){  // ↳ Wiederholt den Schritt, solange i<=19
            var c=p.Offset((int)Round(dx*i),(int)Round(dz*i));  // ↳ Initialisiert c mit p.Offset((int)Round(dx*i),(int)Round(dz*i)…
            if(!c.Inside)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls !c.Inside
            int k=c.Index;  // ↳ Initialisiert k mit c.Index
            if((owner[k]==ignore?baseHeight[k]:top[k])>h+rise*i)return true;  // ↳ Liefert true, falls (owner[k]==ignore?baseHeight[k]:top[k]…
        }  // ↳ Ende von Zählschleife
        return false;  // ↳ Liefert false
    }  // ↳ Ende von Shaded

    // BP-103.13 · Anteil der Sonnenstrahlung je Wetter und Lufttemperatur des offenen Tals ohne Ort: Jahreslauf,
    // Tageslaune und Bewölkung. At ergänzt die Lage des Felds, die Talprognose (WeatherStation.cs) sagt genau diesen
    // Wert für den nächsten Tag an. Die Summe läuft in derselben Reihenfolge wie zuvor in At, das Hofklima bleibt gleich.
    internal static float Flux(string weather)=>weather switch{"sun"=>1,"cloud"=>.66f,"rain"=>.39f,"mist"=>.48f,_=>.32f};  // ↳ Sonne voll, Wolken, Nebel und Regen schwächer.
    internal static float ValleyAir(uint seed,int day,float year,float flux)=>  // ↳ Lufttemperatur des Tals für Tag und Sonnenjahr.
        11.75f+12.8f*Sin((year-.125f)*Tau)+6*(Wind.Noise(seed,day,42)-.5f)+3.6f*(flux-.64f);  // ↳ Jahreslauf, Tageslaune aus Kanal 42 und Bewölkung.

    internal static SoilKind GroundAt(uint seed,Cell p)  // ↳ GroundAt liefert (SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6…
        =>(SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6,(p.Z+36)/6,79)*4);  // ↳ Bestimmt das Ergebnis aus (SoilKind)(int)(Wind.Noise(seed,(p.X+36)/6…

    public LocalClimate At(Cell p,int ignore=0,bool glass=false)  // ↳ Definiert At mit Rückgabetyp LocalClimate
    {  // ↳ Beginn von At
        if(!p.Inside)throw new ArgumentOutOfRangeException(nameof(p));  // ↳ Lehnt die Eingabe mit ArgumentOutOfRangeException ab, falls !p.Inside
        var f=farm.F;  // ↳ Initialisiert f mit farm.F
        uint seed=farm.S.Seed;  // ↳ Initialisiert seed mit farm.S.Seed
        // Preserve the fixed reference hour for growth, even if a map is open.
        var wind=WindAt(p,Wind.At(seed,f.Day,f.Weather,14),ignore,glass);  // ↳ Initialisiert wind mit WindAt(p,Wind.At(seed,f.Day,f.Weather,14)…
        SampleSun(f.Season,f.Date,f.Options.Length);  // ↳ Ruft SampleSun auf
        float h=baseHeight[p.Index],incline=0,damp=0,paving=0;  // ↳ Legt h, incline, damp, paving vom Typ float an
        for(int x=-4;x<=4;x++)for(int z=-4;z<=4;z++){  // ↳ Wiederholt den Schritt, solange x<=4
            var q=p.Offset(x,z);  // ↳ Initialisiert q mit p.Offset(x,z)
            int r=x*x+z*z;  // ↳ Initialisiert r mit x*x+z*z
            if(!q.Inside||r>16)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls !q.Inside||r>16
            int i=q.Index;  // ↳ Initialisiert i mit q.Index
            if(r==1)incline=Max(incline,Abs(h-baseHeight[i]));  // ↳ Setzt incline auf Max(incline,Abs(h-baseHeight[i])), falls r==1
            damp=Max(damp,water[i]*(1-Sqrt(r)*.21f));  // ↳ Setzt damp auf Max(damp,water[i]*(1-Sqrt(r)*.21f))
            paving=Max(paving,sealedGround[i]*(1-Sqrt(r)*.21f));  // ↳ Setzt paving auf Max(paving,sealedGround[i]*(1-Sqrt(r)*.21f…
        }  // ↳ Ende von Zählschleife
        float hours=0,xLight=0,zLight=0;  // ↳ Legt hours, xLight, zLight vom Typ float an
        foreach(var ray in sunlight){  // ↳ Verarbeitet jedes ray aus sunlight
            if(Shaded(p,ray,ignore))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls Shaded(p,ray,ignore)
            hours+=noon.Hours/Steps;  // ↳ Ergänzt hours um noon.Hours/Steps
            xLight+=ray.X/Steps;zLight+=ray.Z/Steps;  // ↳ Ergänzt xLight um ray.X/Steps
        }  // ↳ Ende von Schleife über sunlight
        float shade=1-hours/noon.Hours;  // ↳ Initialisiert shade mit 1-hours/noon.Hours
        float flux=Flux(f.Weather);  // ↳ Anteil der Sonnenstrahlung beim heutigen Wetter, wie in der Talprognose.
        float light=flux*hours*(glass?.87f:1f);  // ↳ Initialisiert light mit flux*hours*(glass?.87f:1f)
        float rain=f.Weather=="rain"?4+16*Wind.Noise(seed,day,87):0;  // ↳ Initialisiert rain mit je nach f.Weather=="rain" entweder 4+16*Wind.Noise… oder 0
        float breeze=wind.Speed;  // ↳ Initialisiert breeze mit wind.Speed
        float air=ValleyAir(seed,day,noon.Year,flux)  // ↳ Beginnt mit der Luft des offenen Tals, die auch die Talprognose ansagt.
            -.11f*h+1.84f*paving-1.61f*damp-2.12f*shade;  // ↳ Ergänzt Höhe, Pflaster, Wassernähe und Schatten des Felds.
        if(f.Weather=="snow")air=Min(-1,air);  // ↳ Setzt air auf Min(-1,air), falls f.Weather=="snow"
        if(glass)air+=4.6f+light*.28f;  // ↳ Ergänzt air um 4.6f+light*.28f, falls glass
        float humidity=Math.Clamp(61+15*damp+10*shade+24*(1-flux)-.94f*(air-13)-1.3f*breeze+(glass?9:0),22,99);  // ↳ Initialisiert humidity mit den begrenzten Wert aus (61+15*damp+10*shade+24*(1-flux)-.94f*…
        // During sustained precipitation the wet canopy limits drying even
        // at an exposed site. The greenhouse has its own humidity balance.
        if(!glass&&rain>0)humidity=Max(humidity,73+rain*.89f);  // ↳ Setzt humidity auf Max(humidity,73+rain*.89f), falls !glass&&rain>0
        if(!glass&&f.Weather=="mist")humidity=Max(humidity,88);  // ↳ Setzt humidity auf Max(humidity,88), falls !glass&&f.Weather=="mist"
        var soil=GroundAt(seed,p);  // ↳ Initialisiert soil mit GroundAt(seed,p)
        float ground=air*.81f+1.2f+light*.32f+1.1f*paving-1.84f*damp;  // ↳ Initialisiert ground mit air*.81f+1.2f+light*.32f+1.1f*paving-1…
        float evaporation=Math.Clamp((light*.54f+Max(0,air)*.32f+breeze*.72f)*(1.23f-humidity*.01f)  // ↳ Initialisiert evaporation mit den begrenzten Wert aus ((light*.54f+Max(0,air)*.32f+breeze*.72f)*…
            *(soil==SoilKind.Sand?1.33f:soil==SoilKind.Ton?.73f:1)*(1+.21f*incline),0,28);
        return new(light,noon.Hours,air,ground,humidity,evaporation,breeze,wind.Gust,  // ↳ Liefert eine neue Instanz mit (light,noon.Hours,air,ground,humidity…
            wind.Shelter,incline,glass,soil,Math.Clamp(shade,0,1),glass?0:rain,h,xLight,zLight);  // ↳ Übergibt wind.Shelter
    }  // ↳ Ende von At
}  // ↳ Ende von ClimateGrid

public sealed partial class Valley  // ↳ Definiert die Klasse Valley
{  // ↳ Beginn von Valley
    ClimateGrid? climate;  // ↳ Legt climate vom Typ ClimateGrid? an
    public ClimateGrid Climate=>climate!=null&&climate.Current(this)?climate:climate=new(this);  // ↳ Climate liefert je nach climate!=null&&climate… entweder climate oder climate=new(this)
    // Snow cover is continuous in farm time. Use the same daily air,
    // shelter and incident sunlight as the crop model for melt.
    ClimateGrid? coverGrid;  // ↳ Legt coverGrid vom Typ ClimateGrid? an
    string coverSky="";  // ↳ Initialisiert coverSky mit ""
    float thawRate;  // ↳ Legt thawRate vom Typ float an
    public float SnowCover=>SnowAt(F.Minutes);  // ↳ SnowCover liefert SnowAt(F.Minutes)
    float SnowAt(double minute)  // ↳ Definiert SnowAt mit Rückgabetyp float
    {  // ↳ Beginn von SnowAt
        float previous=S.Water.SnowAtDawn*.01f;  // ↳ Initialisiert previous mit S.Water.SnowAtDawn*.01f
        float fraction=Math.Clamp((float)(minute/1440),0,1);  // ↳ Initialisiert fraction mit den begrenzten Wert aus ((float)(minute/1440),0,1)
        if(F.Weather=="snow"){  // ↳ Führt den Zweig aus, wenn F.Weather=="snow"
            float snow=.72f+.6f*Wind.Noise(S.Seed,F.Day,87);  // ↳ Initialisiert snow mit .72f+.6f*Wind.Noise(S.Seed,F.Day,87)
            return Math.Min(1,previous+snow*fraction);  // ↳ Liefert den kleineren Wert aus (1,previous+snow*fraction)
        }  // ↳ Ende von Bedingung F.Weather=="snow"
        if(previous<=0)return 0;  // ↳ Liefert 0, falls previous<=0
        var grid=Climate;  // ↳ Initialisiert grid mit Climate
        if(coverGrid!=grid||coverSky!=F.Weather){  // ↳ Führt den Zweig aus, wenn coverGrid!=grid||coverSky!=F.Weather
            coverGrid=grid;coverSky=F.Weather;  // ↳ Setzt coverGrid auf grid
            var area=ClimateAt(Home);  // ↳ Initialisiert area mit ClimateAt(Home)
            thawRate=.036f+.041f*Math.Max(0,area.Temperature)+.019f*area.SunHours+.034f*area.Rain;  // ↳ Setzt thawRate auf .036f+.041f*Math.Max(0,area.Temperature)+…
        }  // ↳ Ende von Bedingung coverGrid!=grid||coverSky!=F…
        return Math.Max(0,previous-thawRate*fraction);  // ↳ Liefert den größeren Wert aus (0,previous-thawRate*fraction)
    }  // ↳ Ende von SnowAt
    void SettleSnow()=>S.Water.SnowAtDawn=(int)MathF.Round(100*SnowAt(1440));  // ↳ SettleSnow liefert S.Water.SnowAtDawn=(int)MathF.Round…

    public Wind Airflow=>Wind.At(S.Seed,F.Day,F.Weather,(float)F.Minutes/60);  // ↳ Airflow liefert Wind.At(S.Seed,F.Day,F.Weather,(float)F…
    public LocalClimate ClimateAt(Site site)=>Climate.At(new((int)Math.Floor(site.X),(int)Math.Floor(site.Z)),site.Id,site.Kind=="glass");  // ↳ ClimateAt liefert Climate.At(new((int)Math.Floor(site.X),…
}  // ↳ Ende von Valley
