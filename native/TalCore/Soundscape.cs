using static System.MathF;  // ↳ Importiert System.MathF

namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

/// <summary>A sound that belongs to a place. Level 0 means it cannot be heard from the listening spot.</summary>
public readonly record struct Source(float Level,float X,float Z);  // ↳ Definiert den Datensatz Source

/// <summary>An animal that calls now and then from its perch.</summary>
public readonly record struct Caller(string Key,float PerMinute,float Level,float X,float Z);  // ↳ Definiert den Datensatz Caller

/// <summary>
/// What can be heard at one spot of the valley at this moment. The model only
/// reads the world: season, hour, weather, wind, snow and what stands or lives
/// nearby. It is the single source for the game's ambience, so the client
/// plays what the simulation shows and nothing that contradicts it.
/// </summary>
public sealed class Soundscape  // ↳ Definiert die Klasse Soundscape
{  // ↳ Beginn von Soundscape
    public float Daylight{get;private set;}  // ↳ Definiert die Eigenschaft Daylight vom Typ float
    /// <summary>1 around sunrise, when most birds sing.</summary>
    public float Dawn{get;private set;}  // ↳ Definiert die Eigenschaft Dawn vom Typ float
    public float Dusk{get;private set;}  // ↳ Definiert die Eigenschaft Dusk vom Typ float
    /// <summary>Wind at the listening spot, 0 to 1. Half of it is the open valley, half what reaches the spot behind hedges and buildings.</summary>
    public float Wind{get;private set;}  // ↳ Definiert die Eigenschaft Wind vom Typ float
    public float Gust{get;private set;}  // ↳ Definiert die Eigenschaft Gust vom Typ float
    public float Rain{get;private set;}  // ↳ Definiert die Eigenschaft Rain vom Typ float
    /// <summary>Likelihood of distant thunder. Only heavy rain with strong gusts brings it.</summary>
    public float Storm{get;private set;}  // ↳ Definiert die Eigenschaft Storm vom Typ float
    /// <summary>Snow on the ground swallows sound.</summary>
    public float Muffle{get;private set;}  // ↳ Definiert die Eigenschaft Muffle vom Typ float
    public float Crickets{get;private set;}  // ↳ Definiert die Eigenschaft Crickets vom Typ float
    public bool Indoors{get;private set;}  // ↳ Definiert die Eigenschaft Indoors vom Typ bool
    public Source Leaves{get;private set;}  // ↳ Definiert die Eigenschaft Leaves vom Typ Source
    public Source Bees{get;private set;}  // ↳ Definiert die Eigenschaft Bees vom Typ Source
    public Source Frogs{get;private set;}  // ↳ Definiert die Eigenschaft Frogs vom Typ Source
    public Source Shore{get;private set;}  // ↳ Definiert die Eigenschaft Shore vom Typ Source
    public Source Glass{get;private set;}  // ↳ Definiert die Eigenschaft Glass vom Typ Source
    public Source Drip{get;private set;}  // ↳ Definiert die Eigenschaft Drip vom Typ Source
    /// <summary>Roof water running into the barrel of the rain station while it rains and the inlet is open.</summary>
    public Source Barrel{get;private set;}  // ↳ Definiert die Eigenschaft Barrel vom Typ Source
    public Source Voices{get;private set;}  // ↳ Definiert die Eigenschaft Voices vom Typ Source
    public Source Machine{get;private set;}  // ↳ Definiert die Eigenschaft Machine vom Typ Source
    /// <summary>Water splashing from the spout of the farm well while someone draws it.</summary>
    public Source Well{get;private set;}  // ↳ Der Brunnen plätschert nur, solange Wasser aus seinem Rohr läuft.
    /// <summary>Wind whistling in the nearest jet of the wind map. Only strong gusts from wind force 6 make a gap sing.</summary>
    public Source Whistle{get;private set;}  // ↳ Ort und Stärke des Pfeifens, 0 bei ruhiger Luft oder ohne Düse in der Nähe.
    /// <summary>Pitch of the whistle against its loop: 1 at about 7 m/s in the jet, higher in a storm.</summary>
    public float WhistlePitch{get;private set;}=1;  // ↳ Wiedergabegeschwindigkeit des Pfeifens zwischen 0,9 und 1,3.
    public List<Caller> Callers{get;}=[];  // ↳ Definiert die Eigenschaft Callers vom Typ List<Caller>

    /// <summary>Calls per minute of one animal, summed over its perches.</summary>
    public float Rate(string key)  // ↳ Definiert Rate mit Rückgabetyp float
    {  // ↳ Beginn von Rate
        float sum=0;  // ↳ Initialisiert sum mit 0
        foreach(var caller in Callers)if(caller.Key==key)sum+=caller.PerMinute;  // ↳ Verarbeitet jedes caller aus Callers
        return sum;  // ↳ Liefert sum
    }  // ↳ Ende von Rate

    static float Smooth(float from,float to,float x)  // ↳ Definiert Smooth mit Rückgabetyp float
    {  // ↳ Beginn von Smooth
        float t=Math.Clamp((x-from)/(to-from),0,1);  // ↳ Initialisiert t mit den begrenzten Wert aus ((x-from)/(to-from),0,1)
        return t*t*(3-2*t);  // ↳ Liefert t*t*(3-2*t)
    }  // ↳ Ende von Smooth
    static float Bump(float hour,float centre,float width)=>Math.Clamp(1-Abs(hour-centre)/width,0,1);  // ↳ Bump liefert den begrenzten Wert aus (1-Abs(hour-centre)/width,0,1)
    static float Near(float distance,float range)=>Pow(Math.Clamp(1-distance/range,0,1),1.5f);  // ↳ Near liefert Pow(Math.Clamp(1-distance/range,0,1),1.5f)

    /// <summary>A bed counts as flowering from the second third of its growth, like the bees shown above it.</summary>
    public static bool Flowering(Bloom.Tile bed)=>bed.Crop.Length>0&&bed.Age>0&&  // ↳ Flowering liefert bed.Crop.Length>0&&bed.Age>0&& (bed…
        (bed.Ready||bed.Round>0||1+bed.Age*3/Math.Max(1,bed.Definition.Days)>=2);  // ↳ Ergänzt die Deklaration von Flowering

    // How much each bird sings in spring, summer, autumn and winter.
    static readonly Dictionary<string,float[]> seasons=new(){  // ↳ Initialisiert seasons mit eine neue Instanz mit ()
        ["finch"]=[1,.6f,.35f,0],["tit"]=[1,.6f,.6f,.45f],["chiff"]=[1,.55f,0,0],["blackbird"]=[1,.6f,.15f,0],  // ↳ Setzt ["finch"] auf [1,.6f,.35f,0]
        ["robin"]=[.2f,.15f,1,1],["pigeon"]=[.8f,1,.6f,0],["crow"]=[.15f,.15f,1,1],["owl"]=[1,.8f,1.3f,1.3f],  // ↳ Setzt ["robin"] auf [.2f,.15f,1,1]
        ["sparrow"]=[1,1,1,.6f],["lark"]=[1,.7f,0,0]};  // ↳ Setzt ["sparrow"] auf [1,1,1,.6f]

    public static Soundscape At(Valley v,double x,double z)  // ↳ Definiert At mit Rückgabetyp Soundscape
    {  // ↳ Beginn von At
        var f=v.F;  // ↳ Initialisiert f mit v.F
        int season=Math.Clamp(f.Season,0,3),length=Math.Max(1,f.Options.Length);  // ↳ Legt season, length vom Typ int an
        float hour=(float)f.Minutes/60f,part=Math.Clamp((f.Date-1f)/length,0,1);  // ↳ Legt hour, part vom Typ float an
        var sun=SunPosition.At(season,f.Date,length,hour);  // ↳ Initialisiert sun mit SunPosition.At(season,f.Date,length,hour)
        string sky=f.Weather;  // ↳ Initialisiert sky mit f.Weather
        bool rain=sky=="rain",snow=sky=="snow",mist=sky=="mist",fair=sky is "sun" or "cloud";  // ↳ Legt rain, snow, mist, fair vom Typ bool an
        var cell=new Cell((int)Math.Floor(x),(int)Math.Floor(z));  // ↳ Initialisiert cell mit ein neues Objekt vom Typ Cell
        var air=v.Airflow;  // ↳ Initialisiert air mit v.Airflow
        var local=cell.Inside?v.Climate.WindAt(cell,air):new LocalWind(air.Speed,air.Gust,0);  // ↳ Initialisiert local mit je nach cell.Inside entweder v.Climate.WindAt… oder new LocalWind(air…
        var s=new Soundscape{  // ↳ Initialisiert s mit ein neues Objekt vom Typ Soundscape
            Daylight=Smooth(-.145f,.12f,sun.Height),  // ↳ Setzt Daylight auf Smooth(-.145f,.12f,sun.Height)
            Dawn=Bump(hour,12.05f-sun.Hours/2+.5f,1.7f),Dusk=Bump(hour,12.05f+sun.Hours/2-.4f,1.6f),  // ↳ Setzt Dawn auf Bump(hour,12.05f-sun.Hours/2+.5f,1.7f)
            Indoors=v.Hall.Indoors(cell),  // ↳ Setzt Indoors auf v.Hall.Indoors(cell)
            Wind=Math.Clamp((local.Speed+air.Speed)/14,0,1),Gust=Math.Clamp((local.Gust-local.Speed)/7,0,1),  // ↳ Setzt Wind auf den begrenzten Wert aus ((local.Speed+air.Speed)/14,0,1)
            Rain=rain?Math.Clamp(.32f+air.Speed*.059f,.33f,1):0,  // ↳ Setzt Rain auf je nach rain entweder Math.Clamp(.32f… oder 0
            Storm=rain?Smooth(11,17,air.Gust):0,  // ↳ Setzt Storm auf je nach rain entweder Smooth(11,17,air… oder 0
            Muffle=Math.Clamp(v.SnowCover+(snow?.2f:0),0,1)};  // ↳ Setzt Muffle auf den begrenzten Wert aus (v.SnowCover+(snow?.2f:0),0,1)

        // The nearest place of each kind decides what reaches the listener.
        float treeAt=float.MaxValue,woodAt=float.MaxValue,beesAt=float.MaxValue,waterAt=float.MaxValue,glassAt=float.MaxValue;  // ↳ Legt treeAt, woodAt, beesAt, waterAt, glassAt vom Typ float an
        float roofAt=float.MaxValue,ridgeAt=float.MaxValue,coolAt=float.MaxValue,coopAt=float.MaxValue,barrelAt=float.MaxValue;  // ↳ Legt roofAt, ridgeAt, coolAt, coopAt, barrelAt vom Typ float an
        Site? tree=null,wood=null,flowers=null,water=null,glass=null,roof=null,ridge=null,cool=null,coop=null,barrel=null;  // ↳ Legt tree, wood, flowers, water, glass, roof, ridge, cool, coop, barrel vom Typ Site? an
        int trees=0;  // ↳ Initialisiert trees mit 0
        float coolLevel=0;  // ↳ Initialisiert coolLevel mit 0
        Dictionary<int,Bloom.Tile>? beds=null;  // ↳ Initialisiert beds mit null
        foreach(var site in v.S.Sites){  // ↳ Verarbeitet jedes site aus v.S.Sites
            float dx=(float)(site.X-x),dz=(float)(site.Z-z),distance=Sqrt(dx*dx+dz*dz);  // ↳ Legt dx, dz, distance vom Typ float an
            void Closer(ref float best,ref Site? found){if(distance<best){best=distance;found=site;}}  // ↳ Definiert die lokale Funktion Closer
            switch(site.Kind){  // ↳ Wählt den Fall für site.Kind
                case "wood" or "apple":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für site.Kind
                    if(site.Kind=="apple"&&v.Fruit(site.Id)?.Stage<2)break;  // ↳ Verlässt den aktuellen Fall oder die Schleife, falls site.Kind=="apple"&&v.Fruit(site.Id)?…
                    if(distance<48)trees++;  // ↳ Erhöht trees um eins, falls distance<48
                    Closer(ref treeAt,ref tree);  // ↳ Ruft Closer auf
                    if(site.Kind=="wood")Closer(ref woodAt,ref wood);  // ↳ Ruft Closer auf, falls site.Kind=="wood"
                    if(season==0)Closer(ref beesAt,ref flowers);  // ↳ Ruft Closer auf, falls season==0
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "bed":  // ↳ Behandelt den Wert "bed"
                    beds??=f.Tiles.ToDictionary(t=>t.Id);  // ↳ Setzt beds nur dann auf f.Tiles.ToDictionary(t=>t.Id), wenn der Wert fehlt
                    if(beds.TryGetValue(site.Id,out var bed)&&Flowering(bed))Closer(ref beesAt,ref flowers);  // ↳ Ruft Closer auf, falls beds.TryGetValue(site.Id,out var bed…
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
                case "pot" or "border":Closer(ref beesAt,ref flowers);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für site.Kind
                case "lake" or "pond":Closer(ref waterAt,ref water);break;  // ↳ Ergänzt die Deklaration von Fallunterscheidung für site.Kind
                case "glass":Closer(ref glassAt,ref glass);break;  // ↳ Behandelt den Wert "glass"
                case "pump":if(rain&&v.Connected(site.Id))Closer(ref barrelAt,ref barrel);break;  // ↳ Behandelt den Wert "pump"
                case "hut" or "house" or "inn" or "shed" or "coop":  // ↳ Ergänzt die Deklaration von Fallunterscheidung für site.Kind
                    Closer(ref roofAt,ref roof);  // ↳ Ruft Closer auf
                    if(site.Kind is "hut" or "inn" or "coop")Closer(ref ridgeAt,ref ridge);  // ↳ Ruft Closer auf, falls site.Kind is "hut" or "inn" or "coop"
                    if(site.Kind=="coop"&&v.S.Flocks.Any(group=>group.Id==site.Id&&group.Birds.Any(bird=>bird.Male&&bird.Adult)))  // ↳ Ruft Closer auf, falls site.Kind=="coop"&&v.S.Flocks.Any(group…
                        Closer(ref coopAt,ref coop);  // ↳ Ruft Closer auf
                    if(site.Kind=="shed"&&v.Cold(site.Id) is {Mode:>0,Racks:>0} room&&distance<coolAt){  // ↳ Führt den Zweig aus, wenn site.Kind=="shed"&&v.Cold(site.Id) is…
                        coolAt=distance;cool=site;coolLevel=room.Mode==2?1:.75f;  // ↳ Setzt coolAt auf distance
                    }  // ↳ Ende von Bedingung site.Kind=="shed"&&v.Cold(site…
                    break;  // ↳ Verlässt den aktuellen Fall oder die Schleife
            }  // ↳ Ende von Fallunterscheidung für site.Kind
        }  // ↳ Ende von Schleife über v.S.Sites
        static Source Place(Site? site,float level)=>site==null||level<=.001f?default:new(level,(float)site.X,(float)site.Z);  // ↳ Definiert die lokale Funktion Place

        float foliage=season switch{0=>.75f,1=>1,2=>.9f,_=>.12f};  // ↳ Initialisiert foliage mit den passenden Fall für season
        s.Leaves=Place(tree,Near(treeAt,30)*Math.Clamp(air.Speed/6.5f,.12f,1)*foliage);  // ↳ Setzt s.Leaves auf Place(tree,Near(treeAt,30)*Math.Clamp(air…

        bool flying=season<3&&s.Daylight>.3f&&fair;  // ↳ Initialisiert flying mit season<3&&s.Daylight>.3f&&fair
        float meadow=cell.Inside&&v.At(cell)==null&&v.FloraAt(cell).Bloom>=.7f?1:0;  // ↳ Initialisiert meadow mit je nach cell.Inside&&v.At(cell)=… entweder 1 oder 0
        float garden=Near(beesAt,10);  // ↳ Initialisiert garden mit Near(beesAt,10)
        if(flying&&Max(meadow,garden)>0){  // ↳ Führt den Zweig aus, wenn flying&&Max(meadow,garden)>0
            float level=Max(meadow*.7f,garden)*(season==2?.5f:1);  // ↳ Initialisiert level mit Max(meadow*.7f,garden)*(season==2?.5f:1)
            s.Bees=meadow*.7f>garden||flowers==null?new(level,(float)x,(float)z):new(level,(float)flowers.X,(float)flowers.Z);  // ↳ Setzt s.Bees auf je nach meadow*.7f>garden||flower… entweder new(level,(float… oder new(level,(float…
        }  // ↳ Ende von Bedingung flying&&Max(meadow,garden)>0

        float night=1-Smooth(.3f,.75f,s.Daylight);  // ↳ Initialisiert night mit 1-Smooth(.3f,.75f,s.Daylight)
        float croak=season<=1?Max(night,rain||mist?.45f:0):0;  // ↳ Initialisiert croak mit je nach season<=1 entweder Max(night… oder 0
        bool reeds=water!=null&&v.S.Fishery?.Pools.Find(pool=>pool.Id==water.Id)?.Reeds==true;  // ↳ Initialisiert reeds mit water!=null&&v.S.Fishery?.Pools.Find(pool…
        s.Frogs=Place(water,Near(waterAt,34)*croak*(reeds?1:.8f));  // ↳ Setzt s.Frogs auf Place(water,Near(waterAt,34)*croak*…
        s.Shore=Place(water,Near(waterAt,15)*(.3f+.7f*Math.Clamp(air.Speed/9,0,1))*(season==3?.4f:1));  // ↳ Setzt s.Shore auf Place(water,Near(waterAt,15)*(.3f+.7f*Math…
        s.Glass=Place(glass,Near(glassAt,18)*s.Rain);  // ↳ Setzt s.Glass auf Place(glass,Near(glassAt,18)*s.Rain)
        s.Drip=Place(roof,Near(roofAt,12)*s.Rain);  // ↳ Setzt s.Drip auf Place(roof,Near(roofAt,12)*s.Rain)
        s.Barrel=Place(barrel,Near(barrelAt,11)*s.Rain);  // ↳ Setzt s.Barrel auf Place(barrel,Near(barrelAt,11)*s.Rain)
        s.Machine=Place(cool,Near(coolAt,13)*coolLevel);  // ↳ Setzt s.Machine auf Place(cool,Near(coolAt,13)*coolLevel)
        s.Well=WellAt(v,x,z);  // ↳ Wasser am Brunnenrohr, wer auch immer pumpt.
        (s.Whistle,s.WhistlePitch)=Whistling(v,x,z,air);  // ↳ Pfeifen in der stärksten Düse in der Nähe und seine Tonhöhe.

        // Two or more people standing together are heard as a murmur.
        int crowd=0;  // ↳ Initialisiert crowd mit 0
        float crowdX=0,crowdZ=0;  // ↳ Legt crowdX, crowdZ vom Typ float an
        foreach(var person in v.S.People){  // ↳ Verarbeitet jedes person aus v.S.People
            if(person.Id==0||v.Indoors(person))continue;  // ↳ Wechselt zum nächsten Durchlauf, falls person.Id==0||v.Indoors(person)
            float dx=(float)(person.X-x),dz=(float)(person.Z-z);  // ↳ Legt dx, dz vom Typ float an
            if(dx*dx+dz*dz>121)continue;  // ↳ Wechselt zum nächsten Durchlauf, falls dx*dx+dz*dz>121
            crowd++;crowdX+=(float)person.X;crowdZ+=(float)person.Z;  // ↳ Erhöht crowd um eins
        }  // ↳ Ende von Schleife über v.S.People
        if(crowd>=2&&s.Daylight>.2f)s.Voices=new(Math.Clamp(.4f+.2f*(crowd-2),0,1),crowdX/crowd,crowdZ/crowd);  // ↳ Setzt s.Voices auf eine neue Instanz mit (Math.Clamp(.4f+.2f*(crowd-2),0,1)…, falls crowd>=2&&s.Daylight>.2f

        float yearly=season switch{1=>1,2=>Math.Clamp(1.2f-part*1.6f,0,.7f),0=>Math.Clamp(part*1.4f-.8f,0,.5f),_=>0};  // ↳ Initialisiert yearly mit den passenden Fall für season
        float chirp=Max(1-Smooth(.2f,.62f,s.Daylight),season==1&&sky=="sun"?.28f*Smooth(.7f,.95f,s.Daylight):0);  // ↳ Initialisiert chirp mit Max(1-Smooth(.2f,.62f,s.Daylight),season=…
        s.Crickets=fair||mist?yearly*chirp*(1-s.Muffle)*(1-.5f*s.Wind):0;  // ↳ Setzt s.Crickets auf je nach fair||mist entweder yearly*chirp*(1-s… oder 0

        // Birds. Rain, snow and strong wind keep most of them quiet. Dawn is their hour.
        float song=(rain?.12f:snow?.3f:mist?.6f:1)*(1-.5f*Smooth(.6f,1,s.Wind));  // ↳ Initialisiert song mit (rain?.12f:snow?.3f:mist?.6f:1)*(1-…
        float day=Smooth(.35f,.7f,s.Daylight),active=Max(day,s.Dawn)*(1+1.5f*s.Dawn);  // ↳ Legt day, active vom Typ float an
        const float calm=.6f;  // ↳ Initialisiert calm mit .6f
        float Share(string key)=>seasons[key][season];  // ↳ Definiert die lokale Funktion Share
        void Call(string key,float perMinute,float level,float px,float pz)  // ↳ Definiert die lokale Funktion Call
        {  // ↳ Beginn von Call
            if(perMinute>.004f&&level>.01f)s.Callers.Add(new(key,perMinute*calm,Math.Clamp(level,0,1),px,pz));  // ↳ Ergänzt new(key,perMinute*calm,Math… in s.Callers, falls perMinute>.004f&&level>.01f
        }  // ↳ Ende von Call
        if(tree!=null){  // ↳ Führt den Zweig aus, wenn tree!=null
            float level=Math.Clamp(1.15f-treeAt/75,.2f,1),density=Math.Clamp(trees/4f,.4f,1.5f);  // ↳ Legt level, density vom Typ float an
            float tx=(float)tree.X,tz=(float)tree.Z;  // ↳ Legt tx, tz vom Typ float an
            Call("finch",.9f*Share("finch")*active*song*density,level,tx,tz);  // ↳ Ruft Call auf
            Call("tit",1.1f*Share("tit")*active*song*density,level,tx,tz);  // ↳ Ruft Call auf
            float twilight=Max(s.Dawn,s.Dusk);  // ↳ Initialisiert twilight mit Max(s.Dawn,s.Dusk)
            Call("blackbird",Share("blackbird")*(1.5f*twilight*(rain?.5f:song)+.25f*day*song),level,tx,tz);  // ↳ Ruft Call auf
            Call("robin",.8f*Share("robin")*Max(day,twilight)*(rain?.4f:snow?.7f:1),level,tx,tz);  // ↳ Ruft Call auf
            var far=wood??tree;  // ↳ Initialisiert far mit wood oder ersatzweise tree
            float farAt=wood!=null?woodAt:treeAt,distant=Math.Clamp(1.1f-farAt/120,.2f,.7f);  // ↳ Legt farAt, distant vom Typ float an
            float fx=(float)far.X,fz=(float)far.Z;  // ↳ Legt fx, fz vom Typ float an
            Call("chiff",.8f*Share("chiff")*active*song*density,Math.Clamp(1.15f-farAt/75,.2f,1),fx,fz);  // ↳ Ruft Call auf
            Call("pigeon",.4f*Share("pigeon")*day*song,distant,fx,fz);  // ↳ Ruft Call auf
            Call("crow",.55f*Share("crow")*day*(rain?.6f:1),distant,fx,fz);  // ↳ Ruft Call auf
            Call("owl",.9f*Share("owl")*(1-Smooth(.02f,.2f,s.Daylight))*(rain?.15f:1),distant,fx,fz);  // ↳ Ruft Call auf
            if(wood!=null){  // ↳ Führt den Zweig aus, wenn wood!=null
                float spring=season==0?1:season==1&&part<.34f?.6f:0;  // ↳ Initialisiert spring mit je nach season==0 entweder 1 oder season==1&&part<…
                Call("cuckoo",.45f*spring*day*song*(hour<13?1:.5f),distant*.85f,fx,fz);  // ↳ Ruft Call auf
            }  // ↳ Ende von Bedingung wood!=null
        }  // ↳ Ende von Bedingung tree!=null
        if(ridge!=null&&s.Daylight>.59f&&(fair||mist))  // ↳ Ruft Call auf, falls ridge!=null&&s.Daylight>.59f&&…
            Call("sparrow",1.6f*Share("sparrow")*song,Math.Clamp(1-ridgeAt/45,.15f,1),(float)ridge.X,(float)ridge.Z);  // ↳ Ruft Call auf
        if(fair&&s.Daylight>.24f){  // ↳ Führt den Zweig aus, wenn fair&&s.Daylight>.24f
            float swifts=season==1?1:season==0&&part>.5f?.5f:0;  // ↳ Initialisiert swifts mit je nach season==1 entweder 1 oder season==0&&part>…
            Call("swift",1.1f*swifts*(1+.8f*s.Dusk),.55f,(float)x+12,(float)z-8);  // ↳ Ruft Call auf
            if(s.Daylight>.6f)Call("lark",.8f*Share("lark")*song,.6f,(float)x-15,(float)z-20);  // ↳ Ruft Call auf, falls s.Daylight>.6f
        }  // ↳ Ende von Bedingung fair&&s.Daylight>.24f
        if(coop!=null)  // ↳ Ruft Call auf, falls coop!=null
            Call("rooster",(1.4f*s.Dawn+.07f*day)*(rain?.5f:1),Math.Clamp(1-coopAt/60,.1f,1),(float)coop.X,(float)coop.Z);  // ↳ Ruft Call auf
        return s;  // ↳ Liefert s
    }  // ↳ Ende von At

    /// <summary>
    /// The farm well splashes while water runs from its spout: from 22 to 78 per cent of filling a can, drawing a
    /// measured amount or treating water, just as the stream is shown at the pump. It does not matter who pumps,
    /// the player or a member of staff. An empty well gives no water and stays silent. Filling a can takes a single
    /// game minute, so the client asks every frame instead of waiting for the next account.
    /// </summary>
    public static Source WellAt(Valley v,double x,double z)
    {
        if(v.S.Water.Well<=0)return default;  // ↳ Ohne Wasser im Brunnen läuft nichts aus dem Rohr.
        float best=0;Site? well=null;  // ↳ Lautester Brunnen in Hörweite.
        foreach(var person in v.S.People){  // ↳ Jede Person kann am Brunnen pumpen.
            if(person.Action is not ("fill" or "draw_well" or "purify")||person.Jobs.FirstOrDefault() is not {} job)continue;  // ↳ Nur Kanne füllen, Brunnen dosieren und Wasser aufbereiten zapfen am Brunnen.
            if(v.By(job.Id) is not {Kind:"well"} site||person.At!=site.Door)continue;  // ↳ Wer noch auf dem Weg ist, pumpt noch nicht.
            double share=person.Work/Math.Max(.001,Valley.Length(job));  // ↳ Anteil der erledigten Arbeit.
            if(share is <=.22 or >=.78)continue;  // ↳ Vorher wird angesetzt, danach abgestellt: der Strahl läuft nur dazwischen.
            float dx=(float)(site.X-x),dz=(float)(site.Z-z),level=Near(Sqrt(dx*dx+dz*dz),18);  // ↳ Über 18 m hinaus geht das Plätschern im Hof unter.
            if(level>best){best=level;well=site;}  // ↳ Der nächste laufende Brunnen zählt.
        }  // ↳ Ende der Personen.
        return well==null||best<=.001f?default:new(best,(float)well.X,(float)well.Z);  // ↳ Der Klang sitzt am Brunnen, nicht bei der Person.
    }  // ↳ Ende von WellAt

    /// <summary>
    /// Gusts below 10 m/s in the jet itself leave every gap silent. Overhead wires start whistling at wind force 6
    /// on the Beaufort scale, whose gusts reach about 10 m/s two metres above the ground.
    /// </summary>
    const float WhistleGust=10;  // ↳ Böe in Metern je Sekunde, ab der eine Düse zu pfeifen beginnt. Ab 18 m/s pfeift sie voll.

    /// <summary>
    /// Wind whistles where the wind map shows a jet: in a gap that squeezes the air between buildings or walls.
    /// The search covers 18 m around the ear in steps of 2 m. The strongest jet wins, the pitch follows its mean wind.
    /// </summary>
    static (Source Whistle,float Pitch) Whistling(Valley v,double x,double z,Wind air)
    {
        // A jet speeds the gusts up by at most 2.2 times, so calmer days need no search.
        if(air.Gust*2.2f<WhistleGust)return (default,1);  // ↳ Bei ruhigem Wetter pfeift nirgends etwas, die Suche entfällt.
        var grid=v.Climate;  // ↳ Dasselbe Windfeld, das die Windkarte zeigt.
        int cx=(int)Math.Floor(x),cz=(int)Math.Floor(z);  // ↳ Feld des Hörpunkts.
        float best=0,bx=0,bz=0,speed=0;  // ↳ Stärkste Düse, ihr Ort und ihr mittlerer Wind.
        for(int dz=-18;dz<=18;dz+=2)  // ↳ Jedes zweite Feld bis 18 m in Nord-Süd-Richtung.
            for(int dx=-18;dx<=18;dx+=2){  // ↳ Jedes zweite Feld bis 18 m in Ost-West-Richtung.
                var p=new Cell(cx+dx,cz+dz);  // ↳ Untersuchtes Feld.
                if(!p.Inside)continue;  // ↳ Außerhalb des Hofs gibt es kein Windfeld.
                float px=p.X+.5f,pz=p.Z+.5f,ex=(float)(px-x),ez=(float)(pz-z),distance=Sqrt(ex*ex+ez*ez);  // ↳ Abstand von der Feldmitte zum Hörpunkt.
                if(distance>19)continue;  // ↳ Nur ein Kreis um den Hörpunkt, keine Ecken des Quadrats.
                var w=grid.WindAt(p,air);  // ↳ Örtlicher Wind in 2 m Höhe wie auf der Windkarte.
                if(w.Character!=AirCharacter.Jet)continue;  // ↳ Nur eine Düse pfeift.
                float level=Smooth(WhistleGust,18,w.Gust)*Smooth(1.08f,1.4f,w.Gain)*Near(distance,24);  // ↳ Stärkere Böen und engere Düsen pfeifen lauter, über 24 m ist nichts mehr zu hören.
                if(level>best){best=level;bx=px;bz=pz;speed=w.Speed;}  // ↳ Merkt die lauteste Düse.
            }  // ↳ Ende der Felder.
        if(best<=.001f)return (default,1);  // ↳ Keine Düse in Hörweite.
        return (new(best,bx,bz),Math.Clamp(.8f+.03f*speed,.9f,1.3f));  // ↳ Je schneller die Luft durch die Düse strömt, desto höher pfeift sie.
    }  // ↳ Ende von Whistling

    /// <summary>What a step sounds like where this person walks: paving, gravel, grass, snow or puddle.</summary>
    public static string Footing(Valley v,Agent walker)  // ↳ Definiert Footing mit Rückgabetyp string
    {  // ↳ Beginn von Footing
        if(v.Hall.Contains(walker.At))return "paving";  // ↳ Liefert "paving", falls v.Hall.Contains(walker.At)
        string ground=v.Map.Speed(walker.Next??walker.At) switch{>2.45=>"paving",>1.5=>"gravel",_=>"grass"};  // ↳ Initialisiert ground mit den passenden Fall für v.Map.Speed(walker.Next??walker.At)
        float snow=v.SnowCover;  // ↳ Initialisiert snow mit v.SnowCover
        if(snow>.3f&&(ground!="paving"||snow>.6f))return "snow";  // ↳ Liefert "snow", falls snow>.3f&&(ground!="paving"||snow>.6f)
        return v.F.Weather=="rain"&&ground!="paving"?"puddle":ground;  // ↳ Liefert je nach v.F.Weather=… entweder "puddle" oder ground
    }  // ↳ Ende von Footing
}  // ↳ Ende von Soundscape
