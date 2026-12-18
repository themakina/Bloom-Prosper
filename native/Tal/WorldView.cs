using Godot;
using Bloom;
namespace Tal;

public partial class WorldView : Node3D
{
    readonly Dictionary<int,(Node3D model,string state)> view=[];
    readonly List<Person> people=[];
    readonly Dictionary<int,Architecture.Interior> interiors=[];
    internal bool Outdoors(int id)=>people[id].Visible;
    internal bool ThresholdLit(int id)=>interiors[id].Spill;
    internal float Lamplight(int id)=>interiors[id].Level;
    void Frontage(MeshInstance3D house,Site site,Address address){
        float z=address.Form switch{HouseForm.New=>2.29f,HouseForm.Inn=>2.095f,HouseForm.Smallholding=>1.755f,_=>2.245f};
        interiors[site.Owner]=new(house,z);
        if(address.Form==HouseForm.New){
            Architecture.Sign(house,address.Number.ToString(),new(-.201f,1.456f,2.469f),.117f,new("203544"));
            return;
        }
        Architecture.Sign(house,Math.Max(1,address.Number).ToString(),new(-.779f,1.78f,z+.074f),.185f,Colors.White);
        if(address.Form==HouseForm.Inn)
            Architecture.Sign(house,"G A S T H O F    "+string.Join(" ",address.InnName.ToUpperInvariant().ToCharArray()),new(0,2.733f,z+.136f),.288f,new("fff2d5"));
    }
    Node3D? parked;
    readonly WeatherView weather=new();
    readonly RidgeBirds sparrows=new();
    internal int Perched=>sparrows.Count;
    readonly Landscape land=new();
    readonly DirectionalLight3D sun=new(){LightColor=new("fff0d4"),LightEnergy=1.07f,ShadowEnabled=true,DirectionalShadowMaxDistance=135};
    readonly Godot.Environment env=new(){
        BackgroundMode=Godot.Environment.BGMode.Color, BackgroundColor=new("adcfe7"),
        AmbientLightSource=Godot.Environment.AmbientSource.Color, AmbientLightColor=new("c1ddfc"), AmbientLightEnergy=.54f,
        FogEnabled=true,FogDensity=.0027f,FogLightColor=new("b6d1de")};
    public readonly Camera3D Eye=new(){Near=.1f,Far=530,Fov=44f};
    public Vector3 Target,Look;
    public float Yaw,Pitch,Distance;
    int? tracked;
    public bool Follow {get=>tracked.HasValue;set{tracked=value?0:null;beforeWork=null;}}
    public bool Tracking(Agent a)=>tracked==a.Id;
    public void Track(Agent a){
        beforeWork=null;closeBed=0;tracked=a.Id;flight=false;facadeHeight=0;Distance=Math.Clamp(Distance,7,16);
        Pitch=Math.Clamp(Pitch,.35f,1.08f);
    }
    float angle,elevation,radius,clock;
    int seen=-1;
    public static Vector3 Grid(Cell c)=>new(c.X+.5f,.12f,c.Z+.5f);
    public static Vector3 Locate(Site site)=>new((float)site.X,0,(float)site.Z);
    public static Vector3 Locate(Agent a)=>new((float)a.X,0,(float)a.Z);
    Valley valley=null!;
    public float Rise(float x,float z)=>(float)valley.Elevation(x,z);
    public Vector3 OnGround(Vector3 p)=>p+Vector3.Up*Rise(p.X,p.Z);
    public void Build(Valley v){
        valley=v;
        AddChild(sun);AddChild(new WorldEnvironment{Environment=env});AddChild(Eye);Eye.Current=true;
        AddChild(land);land.Build(v.S.Seed);AddChild(centre);centre.Build(v);AddChild(weather);weather.Build(Eye);weather.MakeSwifts();life.Build(this);sparrows.Build(this);
        foreach(var a in v.S.People){
            var person=new Person();AddChild(person);person.Build(a.Id==0?v.S.Male:a.Id is 3 or 5,a.Id);
            people.Add(person);
        }
        // A new farm always has a south-facing entrance. Compose around that
        // door and the working area, independently of the town's orientation.
        if(v.F.Day==1&&v.F.Tiles.Count==0){
            Yaw=angle=-.555f;
            Distance=radius=16.95f;Pitch=elevation=.581f;
            Look=Target=Locate(v.Home)+new Vector3(2.59f,0,3.98f);
        }else if(v.S.Sites.FirstOrDefault(s=>s.Kind=="terrace") is {} terrace&&Locate(terrace).DistanceTo(Locate(v.Home))<9){
            Yaw=angle=.374f;
            Distance=radius=16.6f;Pitch=elevation=.426f;
            Look=Target=Locate(v.Home).Lerp(Locate(terrace),.56f)+new Vector3(1.48f,.47f,2.25f);
        }else{
            var dir=Locate(v.Market).Normalized();
            Yaw=angle=Mathf.Atan2(dir.X,dir.Z)-2.36f;
            Distance=radius=24;Pitch=elevation=.652f;
            var garden=v.S.Sites.Where(s=>s.Owner==0&&s.Grows).Take(20).ToArray();
            if(garden.Length==0)Look=Target=Locate(v.Home)+new Vector3(1.6f,0,3.3f);
            else{
                var centre=garden.Aggregate(Vector3.Zero,(sum,b)=>sum+Locate(b))/garden.Length;
                Look=Target=centre.Lerp(Locate(v.Home),.26f);
                Yaw=angle=.34f;
            }
        }
        Refresh(v);
        Camera(v,0,true);
        if(v.F.Minutes is >=300 and <=660&&v.S.Water.OpenGround>=50&&!v.Busy)MorningView(v);
        Display(v,0,false);
    }
    public void Redress(Valley v){
        var old=people[0];var next=new Person();AddChild(next);next.Build(v.S.Male,0);
        next.Transform=old.Transform;people[0]=next;old.QueueFree();
    }
    Node3D? ghost;
    static Node3D Building(Site b){
        if(b.Kind=="pond")return PoolView.Create(b,false,true);
        return b.Kind=="shed"?Architecture.Model(b.Kind,b.Bays+3*b.ExtraRows):Architecture.Model(b.Kind);
    }
    string ghostType="";
    readonly StandardMaterial3D shine=new(){
        Transparency=BaseMaterial3D.TransparencyEnum.Alpha,ShadingMode=BaseMaterial3D.ShadingModeEnum.PerPixel,
        CullMode=BaseMaterial3D.CullModeEnum.Back,Roughness=1
    };
    public void Preview(Site? b,bool possible){
        if(b==null||b.Kind=="path"){
            if(ghost!=null)ghost.Visible=false;
            return;
        }
        if(b.Kind+b.Extension+":"+b.ExtraRows+b.Cultivar+b.Display!=ghostType||ghost==null){
            ghost?.QueueFree();ghostType=b.Kind+b.Extension+":"+b.ExtraRows+b.Cultivar+b.Display;
            ghost=b.Kind=="pot"?Architecture.Tub(b,valley.F.Season):b.Kind=="apple"?OrchardTree.Model(0,0,0,0,false,Valley.Variety(b)):Building(b);
            void Tint(Node n){
                if(n is GeometryInstance3D model){
                    model.MaterialOverride=shine;
                    model.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
                }
                foreach(var child in n.GetChildren())Tint(child);
            }
            Tint(ghost);AddChild(ghost);
        }
        ghost.Visible=true;ghost.Position=OnGround(Locate(b));ghost.RotationDegrees=new(0,-b.Degrees,0);
        shine.AlbedoColor=possible?new Color(.47f,1,.75f,.49f):new Color(1,.21f,.14f,.45f);
    }
    public Vector3? Ground(Vector2 pos,float y=0){
        var origin=Eye.ProjectRayOrigin(pos);var dir=Eye.ProjectRayNormal(pos);
        if(dir.Y>=-.001f)return null;
        if(valley.S.Terrain==null)return origin+dir*((y-origin.Y)/dir.Y);
        return RayHeight(origin,dir,y);
    }
    // The height along a ray is linear between x, z and x-z grid crossings.
    // Test in depth order so a raised bank hides lower ground behind it.
    readonly List<float> cuts=new(300);
    Vector3? RayHeight(Vector3 origin,Vector3 ray,float offset)
    {
        float min=Math.Max(0,(offset+2.41f-origin.Y)/ray.Y),max=(offset-2.41f-origin.Y)/ray.Y;
        if(max<=min)return null;
        cuts.Clear();cuts.Add(min);cuts.Add(max);
        void Cut(float axis,float dir,int half){
            if(Math.Abs(dir)<.000001f)return;
            int first=Math.Max(-half,(int)Math.Ceiling(axis+(dir>0?min:max)*dir));
            int last=Math.Min(half,(int)Math.Floor(axis+(dir>0?max:min)*dir));
            for(int i=first;i<=last;i++)cuts.Add((i-axis)/dir);
        }
        Cut(origin.X,ray.X,36);Cut(origin.Z,ray.Z,36);Cut(origin.X-origin.Z,ray.X-ray.Z,72);
        cuts.Sort();
        float Height(float t){
            var p=origin+ray*t;
            return p.Y-offset-Rise(p.X,p.Z);
        }
        float from=cuts[0],h=Height(from);
        for(int i=1;i<cuts.Count;i++){
            float to=cuts[i],next=Height(to);
            if(h>=0&&next<=0&&h>next)return origin+ray*Mathf.Lerp(from,to,h/(h-next));
            from=to;h=next;
        }
        return null;
    }
    internal static bool HitVolume(Aabb box,Vector3 origin,Vector3 dir,ref float closest){
        float near=0,far=closest;
        for(int axis=0;axis<3;axis++){
            float low=box.Position[axis]-origin[axis],high=box.End[axis]-origin[axis];
            if(Mathf.Abs(dir[axis])<1e-6f){if(low>0||high<0){far=-1;break;}continue;}
            float a=low/dir[axis],c=high/dir[axis];
            near=Math.Max(near,Math.Min(a,c));far=Math.Min(far,Math.Max(a,c));
            if(far<near)break;
        }
        if(far<near||near>=closest)return false;
        closest=near;return true;
    }
    // Pick the closest building face or trunk, even when the pointer is over the roof.
    public Cell? Pick(Valley v,Vector2 cursor)=>Pick(v,cursor,out _);
    internal Cell? Pick(Valley v,Vector2 cursor,out float distance,bool bedsOnly=false){
        var origin=Eye.ProjectRayOrigin(cursor);var dir=Eye.ProjectRayNormal(cursor);
        float closest=Ground(cursor) is {} p?origin.DistanceTo(p):float.PositiveInfinity;
        Cell? hit=null;
        void Consider(Aabb box,Cell at){
            if(HitVolume(box,origin,dir,ref closest))hit=at;
        }
        foreach(var b in v.S.Sites){
            // A low camera can see a whole row of boards above the ground
            // behind it. Keep the actual metre cell for rectangle selection.
            if(b.Form is {} shape){
                if(dir.Y<-.00001f){
                    float y=Rise((float)b.X,(float)b.Z)+Architecture.BedLift(b)+.085f;
                    float t=(y-origin.Y)/dir.Y;
                    var at=origin+dir*t;
                    if(t>0&&t<closest&&shape.Contains(at.X,at.Z)){
                        closest=t;hit=new Cell(Mathf.FloorToInt(at.X),Mathf.FloorToInt(at.Z));
                    }
                }
                continue;
            }
            if(b.Raised){
                var frame=new Aabb(new(b.At.X,Rise((float)b.X,(float)b.Z),b.At.Z),
                    new(b.W,Architecture.FieldLift+Architecture.BoardTop,b.D));
                if(HitVolume(frame,origin,dir,ref closest)){
                    var point=origin+dir*closest;
                    hit=new Cell(Math.Clamp(Mathf.FloorToInt(point.X),b.At.X,b.At.X+b.W-1),
                                 Math.Clamp(Mathf.FloorToInt(point.Z),b.At.Z,b.At.Z+b.D-1));
                }
                continue;
            }
            if(bedsOnly||!b.Solid)continue;
            float height=b.Kind switch{"pond" or "lake"=>.36f,"terrace"=>2.53f,"hut"=>4.5f,"inn"=>7.8f,"house"=>6.2f,"well"=>2.5f,"stand" or "market"=>2.8f,"shed"=>3.1f,
                "coop"=>2.7f,"kitchen"=>3.95f,"wood"=>5,"apple"=>1+(v.Fruit(b.Id)?.Stage??0),"fence"=>1.1f,"lamp"=>3.2f,_=>2.8f};
            if(view.TryGetValue(b.Id,out var shown)&&shown.model is MeshInstance3D shell)
                height=shell.GetAabb().End.Y;
            if(b.Angled){
                // Intersect in model space. A rigid inverse keeps the ray distance comparable.
                var oldOrigin=origin;var oldDirection=dir;
                var inverse=new Basis(Vector3.Up,Mathf.DegToRad(b.Degrees));
                origin=inverse*(origin-OnGround(Locate(b)));dir=inverse*dir;
                var corner=new Vector3(-b.Width*.5f,0,-b.Depth*.5f);
                if(b.Kind=="coop"){
                    Consider(new Aabb(corner,new(b.Width,height,1.9f)),b.At);height=.95f;
                }
                Consider(new Aabb(corner,new(b.Width,height,b.Depth)),b.At);
                origin=oldOrigin;dir=oldDirection;continue;
            }
            var box=new Aabb(new(b.At.X,Rise((float)b.X,(float)b.Z),b.At.Z),new(b.W,height,b.D));
            if(b.Kind=="coop"){
                // Only the rear house blocks a high ray. Leave the space over the run open.
                var half=b.Dir%2==0?new Vector3(b.W,2.7f,1.9f):new Vector3(1.9f,2.7f,b.D);
                var rear=box.Position+new Vector3(b.Dir==1?b.W-half.X:0,0,b.Dir==2?b.D-half.Z:0);
                Consider(new Aabb(rear,half),b.At);
                box.Size=new(b.W,.95f,b.D);
            }
            Consider(box,b.At);
        }
        distance=closest;
        return hit;
    }
    static readonly (int dx,int dz)[] LaneOffsets=[(0,-1),(1,0),(0,1),(-1,0),(1,-1),(1,1),(-1,1),(-1,-1)];
    static int LinkMask(Site site, Dictionary<Cell,string> lanes){
        if(site.Kind is not ("path" or "fence"))return 0;
        int mask=0;
        for(int i=0;i<LaneOffsets.Length;i++){
            var (dx,dz)=LaneOffsets[i];
            if(lanes.GetValueOrDefault(site.At.Offset(dx,dz))==site.Kind)mask|=1<<i;
        }
        return mask;
    }
    readonly LivingAir life=new();
    internal int AirDetails=>life.Visible;
    internal LivingAir AirLife=>life;
    readonly Dictionary<int,MeshInstance3D> rotors=[];
    readonly HashSet<int> running=[];
    internal bool HasRotor(int id)=>rotors.ContainsKey(id);
    internal bool CoolingNow(int id)=>running.Contains(id);
    readonly List<(OmniLight3D light,bool municipal,int id)> streetLights=[];
    readonly Dictionary<int,(MeshInstance3D node,int level,decimal precise)> topsoils=[];
    bool lastLit,lastSwitch,lightsDirty;
    MeshInstance3D? intakeHandle;
    int intakeId;

    internal readonly GardenReflection Mirrors=new();
    bool localMirrors;
    void Refresh(Valley v){
        intakeHandle=null;gauge=wellGauge=null;
        foreach(int id in panes.Keys.Where(id=>v.By(id)?.Kind!="glass").ToArray())panes.Remove(id);
        running.Clear();
        foreach(var q in v.CoolingPlan())if(q.Enabled)running.Add(q.Site);
        foreach(int id in rotors.Keys.Where(x=>v.Cold(x)==null).ToArray())rotors.Remove(id);
        land.Sync(v);
        weather.UpdateRoofs(v);
        signals.Start();
        var sites=v.S.Sites;
        bedSurface.Clear();
        foreach(var site in sites)if(site.Grows){
            foreach(var c in site.Cells())bedSurface[c]=site;
            if(site.Kind=="glass")bedSurface.TryAdd(site.Door,site);
        }
        var lanes=sites.Where(b=>b.Kind is "path" or "fence").ToDictionary(b=>b.At,b=>b.Kind);
        SquareMeshes(v,lanes);
        var ids=sites.Select(x=>x.Id).ToHashSet();
        foreach(int id in view.Keys.Where(k=>!ids.Contains(k)).ToArray()){view[id].model.QueueFree();view.Remove(id);topsoils.Remove(id);RemovePlant(id);}
        var sale=new[]{v.Player,v.Helper}.Select(a=>a.Jobs.FirstOrDefault() is {Tool:"sell"} j&&a.At==j.Goal&&a.Next==null?j:null).FirstOrDefault(j=>j!=null);
        IndexPlots(v.Diary.Trials);
        var crops=v.F.Tiles.ToDictionary(t=>t.Id);
        foreach(var b in sites){
            if(!IndividualSquare&&b.Owner==1&&b.Kind is "path" or "border")continue;
            var bed=b.Grows?crops.GetValueOrDefault(b.Id):null;
            if(bed is {Crop.Length:>0})signals.Sample(v,bed,b);
            decimal precise=bed==null?0:v.Game.ExactMoisture(bed);
            int moisture=(int)precise;
            int stage=PhaseOf(bed);
            bool home=b.Kind is "hut" or "house" or "inn";
            int stock=home?v.AddressOf(b).ModelKey:b.Kind is "border" or "terrace"?v.F.Season*3+b.Id%3:b.Id==sale?.Id?sale.Units:0;
            if(b.Kind=="shed")stock=b.Bays+3*b.ExtraRows+(v.Cold(b.Id) is {} room?room.Solar?18:9:0);
            var orchard=b.Kind=="apple"?v.Fruit(b.Id):null;
            int rings=orchard==null?0:Math.Clamp((orchard.Days-9)*2/(v.F.Options.Length*3),0,14);
            int cut=orchard==null?-1:v.SincePruning(b.Id);
            if(cut>=6)cut=-1;
            int mask=b.Form!=null?0:b.Grows?Architecture.BedEdges(b,bedSurface):LinkMask(b,lanes);
            string key=$"{(b.Kind=="hut"?v.Bin==null?0:v.Bin.Ready?3:v.Bin.Running?2:1:0)}:{(b.Kind=="pond"&&v.PoolAt(b.Id)?.Reeds==true)}:{b.Extension}:{b.ExtraRows}:{b.Skew}:{b.Pavers}:{b.Raised}:{mask}:{(b.Kind is "wood" or "apple" or "pot"?v.F.Season:0)}:{b.Cultivar}:{orchard?.Stage}:{orchard?.Fruit}:{b.At}:{b.Dir}:{bed?.Crop}:{bed?.Density}:{stage}:{bed?.Weed}:{stock}:{(b.Id==sale?.Id?sale.K:"")}";
            if(b.Form!=null)key+=$":{b.Form.Slice}:{b.Form.Area}";
            if(orchard!=null)key+=$":{rings}:{cut}";
            if(b.Kind=="yard"){
                var plan=v.ConstructionPlan(b);
                key+=$":yard:{plan.Step}:{string.Join(",",plan.Parts.Select(p=>p.Staged))}";
            }
            if(b.Kind=="market"&&v.S.Retail is {} shop){
                key+=":"+string.Join(',',shop.Shelves.Select(p=>v.OnShelf(p.Key)));
                if(shop.Order is {} o)key+=":"+ (o.Total()-o.Delivered-o.OnBoard);
            }
            char arm=markedPlots.GetValueOrDefault(b.Id);
            if(arm!=default)key+=":"+arm;
            if(view.TryGetValue(b.Id,out var old)){
                if(old.state==key){
                    if(bed!=null&&stage>0)Tissue(v,bed,b.Kind=="glass");
                    if(bed!=null&&topsoils.TryGetValue(b.Id,out var cover)&&cover.precise!=precise){
                        cover.node.MaterialOverride=Crops.FieldSkin(moisture);
                        topsoils[b.Id]=(cover.node,moisture,precise);
                    }
                    continue;
                }
                topsoils.Remove(b.Id);
                old.model.QueueFree();
            }
            Node3D model=b.Kind switch {
                "path" or "fence"=>Lanes.Model(b,mask,v.S.Terrain),
                "wood" or "apple"=>OrchardTree.Model(b.Id%5,orchard?.Stage??3,orchard?.Fruit??0,v.F.Season,b.Kind=="wood",Valley.Variety(b),rings,cut),
                "bed"=>new Node3D(),
                "pot"=>Architecture.Tub(b,v.F.Season),
                "yard"=>Architecture.SiteWork(b,v.ConstructionPlan(b)),
                "shed"=>Architecture.Model(b.Kind,stock),
                "lake" or "pond"=>PoolView.Create(b,v.PoolAt(b.Id)!.Reeds),
                _=>Architecture.Model(b.Kind,stock,b.Id==sale?.Id?sale.K:"")
            };
            if(b.Kind=="shed"&&stock>9)rotors[b.Id]=Architecture.Fan(model,b);
            if(b.Kind=="hut"&&v.Bin is {} bin)Architecture.AddComposter(model,bin);
            if(home)Frontage((MeshInstance3D)model,b,v.AddressOf(b));
            if(b.Kind=="glass")panes[b.Id]=(model.GetNode<MeshInstance3D>("Schiebetür"),new(model,b,v));
            if(b.Kind=="pump")Architecture.AddIntake(model,v.Connected(b.Id));
            if(b.Kind=="market"){
                Architecture.Sign(model,"FACHMARKT   ·   "+v.S.Village.ToUpperInvariant(),new(0,2.361f,1.412f),.202f,Colors.White);
                Architecture.ShopFloor(model,v);
                pickupHatch=model.GetNode<MeshInstance3D>("Klappe");
            }
            if(b.Kind=="coop")model.AddChild(new BirdView{Name="Flock"});
            if(b.Kind is "wood" or "apple")TreeQuality(model);
            if(bed!=null){
                int variant=Crops.Variant(v.S.Seed,b.At);
                var crop=b.Form is {} form?Crops.FreeBed(form,bed.Crop,stage,bed.Weed,variant,bed.Density,b.Raised):
                    Crops.Model(bed.Crop,stage,false,bed.Weed,variant,bed.Density,b.Kind=="glass");
                model.AddChild(crop);
                if(b.Form==null)Architecture.EdgeBoards(crop,mask,variant,b.Raised);
                var soil=crop.GetNode<MeshInstance3D>("Krume");
                soil.MaterialOverride=Crops.FieldSkin(moisture);
                topsoils[b.Id]=(soil,moisture,precise);
                if(stage>0)Tissue(v,bed,b.Kind=="glass",crop.GetNode<MeshInstance3D>("Kultur"));
                else RemovePlant(b.Id);
                crop.Position=Vector3.Up*Architecture.BedLift(b);
                if(arm!=default)model.AddChild(Architecture.PlotMarker(arm,b));
            }
            model.Position=OnGround(Locate(b));
            if(b.Kind is not ("path" or "fence"))model.RotationDegrees=new(0,-b.Degrees,0);
            AddChild(model);view[b.Id]=(model,key);
        }
        land.GroundShadows(view);
        if(localMirrors)Mirrors.Update(v,view);
        wellGauge=view[v.Well.Id].model.GetNode<MeshInstance3D>("Pegel");
        if(v.Pump is {} station){
            intakeId=station.Id;
            gauge=view[station.Id].model.GetNode<MeshInstance3D>("Pegel");
            intakeHandle=view[station.Id].model.GetNode<MeshInstance3D>("Regenventil");
        }
        streetLights.Clear();
        foreach(var lamp in sites)
            if(lamp.Kind is "lamp" or "lantern" && view[lamp.Id].model.GetNodeOrNull<OmniLight3D>("Light") is {} light)
                streetLights.Add((light,lamp.Owner==1,lamp.Id));
        lightsDirty=true;
        life.Place(v);sparrows.Place(v,view);
        signals.Finish();
        seen=v.Revision;
    }
    internal int Impressions=>windMap.Impressions;
    public void Display(Valley v,float dt,bool paused){
        if(seen!=v.Revision)Refresh(v);
        if(!paused){clock+=dt;GrowShoots();}
        MoveHatch(v);
        if(intakeHandle is {} valve){
            float angle=v.Connected(intakeId)?0:Mathf.Pi*.5f;
            valve.Rotation=new(0,0,dt==0?angle:Mathf.MoveToward(valve.Rotation.Z,angle,dt*6));
        }
        windMap.Begin(v,clock);
        signals.Animate(clock);
        float day=(float)v.F.Minutes/60;weather.UpdateWeather(dt,v.F.Weather,day,paused,v.Airflow);
        Haven.Poll();
        Crops.PollSoil();
        PollPanorama();
        float colour=Illuminate(v,day,paused?0:dt);
        life.Conditions(windMap.DustFields,v.Airflow.Gust,windMap.LooseLeaves>0&&v.SnowCover<=0);
        life.Ground(windMap.Pickup,windMap.Picks,new(Look.X,Look.Z));
        life.Show(v.F.Season,v.F.Weather,colour);
        sparrows.Show(life.Quality,v.F.Season,v.F.Weather,colour,clock);
        weather.Fly(paused?0:dt,v.F.Weather,v.F.Season,colour);
        Architecture.CottageDaylight(colour);
        centre.ShowHall(v,Eye.Position,Look,colour,dt,people[0]);
        foreach(var (id,lights) in interiors)
            lights.Set(id==0?!v.Sleeping:v.WindowsLit(v.S.People[id]),colour,lightQuality);
        foreach(var pool in v.Waters.Pools){
            var water=(PoolView)view[pool.Id].model;
            water.SetLilies(v.F.Season,(v.F.Date-1+(float)v.F.Minutes/1440)/v.F.Options.Length,colour,v.SnowCover);
            water.SurfaceWeather(waterDetail,weather.Rain,colour);
            water.ShowPool(pool,clock,Eye.Position.DistanceTo(water.Position),
                v.Player.Work>0&&v.Player.Jobs.FirstOrDefault()?.Id==pool.Id);
        }
        if(!paused)foreach(int id in running)rotors[id].RotateObjectLocal(Vector3.Back,dt*(v.Cold(id)!.Mode==2?9:5));
        foreach(var f in v.S.Flocks){
            var birds=view[f.Id].model.GetNode<BirdView>("Flock");
            bool damp=v.F.Weather is "rain" or "snow";
            birds.Display(f,paused?0:dt*(damp?.68f:1),colour<.23f,damp);
            birds.Brush(windMap);
        }
        bool lit=colour<.5f;
        if (lit!=lastLit || lastSwitch!=v.S.Lights || lightsDirty){
            foreach(var (light,publicLamp,id) in streetLights) light.Visible=lit&&(publicLamp||v.S.Lights&&v.Connected(id));
            lastLit=lit;lastSwitch=v.S.Lights;lightsDirty=false;
        }
        var pouring=Pouring(v);
        foreach(var a in v.S.People){
            var person=people[a.Id];
            person.Visible=(a!=v.Helper||v.HelperPresent)&&(a!=v.Player||!v.Sleeping)&&!v.Indoors(a);if(!person.Visible)continue;
            person.Place(this,person.WorkPosition(v,a));
            var companion=v.Companion(a);
            // A household in the garden centre looks at its rack, at the till or at the customer ahead.
            var guest=a.Id>=2?v.GuestOf(a.Id):null;
            int place=v.TillPlace(a.Id);
            Vector3 direction=Vector3.Zero;
            if(a.Next is Cell next)direction=Grid(next)-person.Position;
            else if(place==0&&a.Jobs.Count==0&&a.At==v.TillSpot(0))direction=Grid(v.Hall.Counter)-Grid(v.Hall.Checkout);
            else if(place>0&&a.At==v.TillSpot(place))direction=Grid(v.TillSpot(place-1))-person.Position;
            else if(guest is {Stop:>0,Leaving:false}&&a.Jobs.Count==0&&v.Hall.Bay(guest.Wanted[guest.Stop-1]) is {} rack&&rack.Access==a.At)
                direction=Grid(rack.Shelf)-person.Position;
            else if(a.Jobs.FirstOrDefault()?.Tool is "sift" or "blend")direction=Locate(v.Home)+new Vector3(-2.19f,0,2.156f)-person.Position;
            else if(a.Jobs.FirstOrDefault() is {Tool:"take_pack" or "give_back"} pick)direction=Grid(v.Hall.Bay(pick.K).Shelf)-person.Position;
            else if(a.Jobs.FirstOrDefault()?.Tool=="collect_goods"&&v.PendingPurchase is {InHall:true})direction=Grid(v.Hall.World(43,9))-person.Position;
            else if(a.Jobs.FirstOrDefault()?.Tool=="hoe")direction=new(1,0,1);
            else if(a.Jobs.FirstOrDefault()?.Tool=="plant")direction=Vector3.Forward;
            else if(person.Fixture is {} tap)direction=tap-person.Position;
            else if(a.Jobs.Count>0&&v.By(a.Jobs[0].Id) is {} b)direction=Locate(b)-person.Position;
            else if(companion!=null)direction=Locate(companion)-Locate(a);
            person.Prepare(v,a,direction,dt,paused);
            string pose=companion!=null?"greet":a.Action switch {
                "draw_well" or "draw_tank" or "purify"=>"fill","empty_can"=>"water",
                "take_pack"=>"load","give_back"=>"deliver","mount" or "unbolt"=>"build",
                "collect_goods"=>"load","receive_goods"=>"deliver","switch_site"=>"hen_feed",
                "blend"=>"cook","sift"=>"hen_feed","packrun"=>"load","handout"=>"sell","unload" or "recall"=>"deliver",
                "save_seed" or "cross"=>"weed","roots"=>"water","fish_filter"=>"plant","fish_feed"=>"hen_feed","fish_clean"=>"hoe",
                "fish_stock" or "fish_give"=>"fish_pail",_=>a.Action
            };
            var job=a.Jobs.FirstOrDefault();
            bool mine=a==v.Player;
            var incoming=mine?v.InBasket:null;
            var order=v.PendingPurchase;
            bool carrying=order is {OnBoard:>0}&&order.Carrier==a.Id;
            if(carrying&&pose=="walk")pose="carry";
            if(carrying&&pose=="idle")pose="holding";
            if(pose=="return")pose="deliver";
            bool gathering=mine&&job?.Tool=="harvest";
            if(incoming!=null||gathering){
                if(pose=="walk")pose="carry";
                if(pose=="idle")pose="holding";
            }
            if(pose=="idle"&&job?.Tool is "sell" or "deliver" or "return" or "handout" or "recall" or "unload")pose="holding";
            bool basket=guest is {Basket.Count:>0};
            if(a.Shopping!=null||basket)pose=a.Next==null?"holding":"carry";
            bool loaded=pose is "carry" or "load" or "sell" or "deliver" or "holding";
            bool pushing=mine&&v.HasBarrow&&v.WheelHolder==null&&(loaded||gathering);
            person.gatherAtBed=gathering&&pose=="harvest";
            windMap.Touch(person.Position,.83f);
            if(pushing)windMap.Touch(person.Position+person.Basis.Z*.86f,1);
            person.Barrow(pushing,v.Map);
            if(a.Shopping is {} purchase)
                person.Cargo(purchase.K,purchase.Units,purchase.Units>6);
            else if(basket)person.MarketBasket(guest!.Basket);
            else if(carrying)person.Packages(order!,v.F.Up["bag"]>0||pushing);
            else if(job?.Tool=="collect_goods")person.Cargo("empty",0,v.F.Up["bag"]>0||pushing);
            else if(gathering||incoming!=null)
                person.HarvestCargo(v);
            else if(loaded&&job!=null)
                person.Cargo(job.K,job.Units,v.F.Up["bag"]>0||pushing);
            if(mine&&v.HasBarrow){
                if(parked==null){
                    parked=Person.ParkedBarrow();AddChild(parked);
                    parked.Position=OnGround(Locate(v.Home)+new Vector3(-1.65f,.015f,2.38f));
                    parked.Rotation=new(0,Mathf.Pi/2,0);
                }
                parked.Visible=!pushing&&incoming==null&&v.WheelHolder==null;
            }
            bool digging=pose=="earth";
            if(digging)pose="hoe";
            double d=job==null?0:digging?Valley.Duration(pose):Valley.Length(job);
            person.Dose=job==null?0:job.Tool=="empty_can"?v.S.Water.Can:job.Tool=="hen_water"&&v.S.Flocks.Find(f=>f.Id==job.Id) is {} pen?Math.Min(v.S.Water.Can,pen.Need-pen.Water):Math.Min(v.S.Water.Can,v.WaterRequired(job));
            bool carryCan=pose is "walk" or "idle"&&job?.Tool is "fill" or "draw_well" or "draw_tank" or "purify"
                or "store" or "empty_can" or "water" or "roots" or "hen_water";
            if(carryCan)pose=pose=="walk"?"carry_can":"hold_can";
            person.WaterMotion(v,job,carryCan);
            person.Pose(clock,(float)a.Metres,pose,d>0?(float)(digging?a.Work/d%1:a.Work/d):0,gathering?v.F.Find(job!.Id)?.Crop??"":job?.K??"");
            if(mine&&!paused&&dt>0)
                person.LeaveTracks(windMap,clock,v.S.Water.OpenGround>35||v.SnowCover>.13f);
            if(mine&&pouring==null)ShowPour(person,a.Action=="water"&&job is {Tool:"water"}?job.Id:0);
        }
        ShowCrew(v,dt,paused,pouring);
        GardenHardware(v,dt,paused);
        windMap.End();
    }
}
