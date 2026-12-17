using Godot;
using Bloom;
namespace Tal;

public partial class WorldView
{
    readonly CentreView centre=new();
    internal CentreView Centre=>centre;
    internal void ShelfView(Cell cell){
        var target=Grid(cell);
        Focus(new(target.X,0,target.Z),6.36f);
        facadeHeight=.89f;
        Yaw=-valley.Hall.Turn*Mathf.Pi*.5f;
        Pitch=.552f;
    }
    internal Cell? MarketPick(Vector2 cursor){
        var origin=Eye.ProjectRayOrigin(cursor);
        var dir=Eye.ProjectRayNormal(cursor);
        if(dir.Y>=-.001f)return null;
        var point=origin-dir*(origin.Y/dir.Y);
        var hit=new Cell(Mathf.FloorToInt(point.X),Mathf.FloorToInt(point.Z));
        if(!valley.Hall.Contains(hit))return null;
        return centre.Pick(valley,origin,dir,hit);
    }
}

// World positions, logical collision and interaction volumes all derive from the same floor plan.
internal partial class CentreView:Node3D
{
    readonly Node3D shell=new(),fixtures=new(),trolley=new(),parcels=new(),warehouse=new();
    readonly Dictionary<string,MultiMeshInstance3D> stock=[];
    readonly Dictionary<string,ArrayMesh> models=[];
    readonly Dictionary<CartSize,ArrayMesh> frames=[];
    readonly List<OmniLight3D> lamps=[];
    readonly List<(Aabb Volume,Cell Cell)> targets=[];
    readonly MeshInstance3D[] doors=[new(),new()];
    readonly MeshInstance3D gate=new(),frame=new(),envelope=new();
    readonly MeshInstance3D marker=new();
    readonly Label3D destination=new();
    Label3D release=null!;
    public float Aperture {get;private set;}
    public bool Cutaway=>!shell.Visible;
    public int Packages {get;private set;}
    public bool Supported {get;private set;}=true;
    public int Facing(string key)=>stock[key].Multimesh.VisibleInstanceCount;
    // The shelf label of an article as it stands in the aisle, null while it is out of sight.
    internal string? ShelfLabel(string name)=>prices.FirstOrDefault(l=>l.Visible&&l.Text.StartsWith(name,StringComparison.Ordinal)&&l.Text[name.Length] is '\n' or ' ')?.Text;
    public int InTrolley {get;private set;}
    internal Vector3 TrolleyAt=>trolley.GlobalPosition;
    string loadKey="",dispatchKey="",reserveKey="";
    int revision=-1;

    static Label3D Board(Node3D owner,string text,Vector3 position,float h,bool fixedSign=false){
        var sign=new Label3D{Text=text,Position=position,FontSize=60,PixelSize=h/60,
            Modulate=new Color("fffbec"),OutlineModulate=new Color("143c37"),OutlineSize=11,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,VisibilityRangeEnd=fixedSign?78:26,
            Billboard=fixedSign?BaseMaterial3D.BillboardModeEnum.Disabled:BaseMaterial3D.BillboardModeEnum.Enabled};
        if(fixedSign)sign.Rotation=new(0,-Mathf.Pi*.5f,0);
        owner.AddChild(sign);return sign;
    }
    internal void Build(Valley v){
        var hall=v.Hall;
        RenderingServer.GlobalShaderParameterSet("bp_district",WeatherView.DistrictAxis(hall.Turn));
        Name="Gartenforum";Rotation=new(0,-hall.Turn*Mathf.Pi*.5f,0);
        MeshInstance3D Part(string key)=>new(){Name=key,Mesh=Architecture.CentreMesh(key,hall)};
        AddChild(Part("base"));AddChild(shell);AddChild(fixtures);
        envelope.Mesh=Architecture.CentreMesh("roof",hall);AddChild(envelope);
        var strips=Part("lamps");
        strips.MaterialOverride=new StandardMaterial3D{AlbedoColor=new("fff3e3"),
            EmissionEnabled=true,Emission=new("fff3df"),EmissionEnergyMultiplier=1.65f};
        envelope.AddChild(strips);
        fixtures.AddChild(Part("bay"));
        Haven.Place(fixtures,Haven.Prop.Can,new(43.48f,.8965f,10.31f),-.84f);
        // The first bay remains reserved for live order stacks.
        for(int i=1;i<4;i++){
            float x=47+i*3.93f;
            Haven.Place(fixtures,Haven.Prop.Crate,new(x-.93f,.155f,9.12f),i*.08f);
            Haven.Place(fixtures,Haven.Prop.Crate,new(x+.72f,1.313f,9.29f),-.117f*i);
            if(i!=2)Haven.Place(fixtures,Haven.Prop.Barrel,new(x+.66f,.155f,9.47f),i*2.35f);
        }
        Board(shell,"W E I T E N T A L    /    G A R T E N   +   B A U",new(43.14f,4.14f,-1.62f),.47f,true);
        Board(shell,"AUSGABE   01",new(43.14f,4.14f,9.34f),.37f,true);
        Board(this,"EINGANG",new(43.37f,2.77f,2),.193f);
        Board(fixtures,"KASSE",new(45.46f,1.77f,4.7f),.209f);
        Board(fixtures,"WAGEN",new(44.51f,1.44f,-.5f),.196f);
        release=Board(this,"ABHOLUNG",new(42.97f,2.49f,9.45f),.205f);
        var glass=Architecture.CentreMesh("door",hall);
        foreach(var door in doors){door.Mesh=glass;AddChild(door);}
        gate.Mesh=Architecture.CentreMesh("gate",hall);AddChild(gate);
        foreach(var size in Enum.GetValues<CartSize>())frames.Add(size,Architecture.Trolley(size));
        var stand=new MeshInstance3D{Mesh=frames[CartSize.Einkaufswagen],Position=new(44.5f,.013f,-.49f)};
        PutWheels(stand,new MeshInstance3D[4]);
        PutWheels(frame,wheels);
        fixtures.AddChild(stand);
        targets.Add((new(new(44,0,-1),new(1,1.2f,1)),hall.Carts));
        targets.Add((new(new(45,0,4),new(1,1.55f,2)),hall.Counter));
        targets.Add((new(new(43,0,8),new(1,2.4f,3)),hall.Dock));
        targets.Add((new(new(43,0,1),new(1,2.69f,2)),hall.Door));
        Board(this,"FREILAND  /  GARTENCENTER",new(53,2.5f,-11.48f),.165f);
        foreach(var bay in hall.Bays){
            var product=Valley.RangeGoods[bay.Product];
            var slot=hall.Local(bay.Shelf);
            Vector3 origin=new(slot.X,0,slot.Z);
            targets.Add((new(origin,new(1,1.635f,1)),bay.Shelf));
            var mesh=Architecture.DisplayProduct(bay);models[product.Key]=mesh;
            var living=Valley.Potted(product.Key)||product.Kind==SupplyKind.Obstbäume;
            int n=Math.Min(living?4:24,product.Shelf);
            var group=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=mesh,InstanceCount=n};
            var bounds=mesh.GetAabb();
            for(int i=0;i<n;i++){
                // Take two-deep facings in pairs. Spread packets over three
                // shelves, and keep each container resting on the actual deck.
                float turn=Wind.Noise(2293,slot.X,slot.Z,i)-.5f;
                float shift=Wind.Noise(4817,slot.X,slot.Z,i)-.5f;
                int column=i/2;
                float deck=living?.185f:.1825f+column%3*.445f;
                var pos=living?new Vector3(.261f+i%2*.477f,deck,.674f-i/2*.34f):
                    new Vector3(.159f+column%4*.227f,deck,(i==0||i>1&&i%2==1)?.671f:.345f);
                if(product.Key=="werk.spaten"){pos.X=.5f;pos.Z=.257f;turn=shift=0;deck=.2055f;}
                var basis=new Basis(Vector3.Up,turn*(living?4.6f:.087f));
                if(living)basis=basis.Scaled(Vector3.One*(.932f+turn*.09f));
                var extent=new Transform3D(basis,Vector3.Zero)*bounds;
                pos.Y=deck-extent.Position.Y;
                pos.Z+=shift*(living?.016f:.035f);
                if(!living){
                    // Keep deep packs behind the guard and clear of the back panel.
                    pos.Z=Math.Clamp(pos.Z,.152f-extent.Position.Z,.826f-extent.End.Z);
                    float slack=Math.Max(0,.222f-extent.Size.X);
                    pos.X+=turn*slack*.61f;
                }
                group.SetInstanceTransform(i,new Transform3D(basis,pos));
                Supported&=Mathf.Abs(pos.Y+extent.Position.Y-deck)<.0001f;
            }
            var facing=new MultiMeshInstance3D{Position=origin,Multimesh=group,VisibilityRangeEnd=43};
            fixtures.AddChild(facing);stock.Add(product.Key,facing);
            racks.Add((origin+(living?new Vector3(.5f,1.548f,.195f):new Vector3(.5f,1.546f,.936f)),product));
        }
        for(int i=0;i<24;i++){
            var label=Board(fixtures,"",Vector3.Zero,.1f);
            label.Visible=false;label.VisibilityRangeEnd=16;label.OutlineSize=4;
            prices.Add(label);
        }
        foreach(var run in hall.Bays.GroupBy(b=>b.Run)){
            var place=hall.Local(run.First().Shelf);
            var legend=string.Join(" · ",run.Select(b=>Valley.RangeGoods[b.Product].Kind.ToString()).Distinct());
            var label=Board(fixtures,$"{run.Key+1:00}   {legend}",new(place.X+run.Count()*.5f,2.15f,place.Z+.45f),.199f);
            label.VisibilityRangeBegin=9;label.VisibilityRangeEnd=37;
            aisles.Add(label);
        }
        foreach(float x in new[]{46f,56f})foreach(float z in new[]{-6f,3.8f}){
            var light=new OmniLight3D{Position=new(x,3.9f,z),LightColor=new("fff2d6"),OmniRange=10,ShadowEnabled=false,DistanceFadeEnabled=true,DistanceFadeBegin=34,DistanceFadeLength=12};
            AddChild(light);lamps.Add(light);
        }
        AddChild(trolley);trolley.AddChild(frame);AddChild(parcels);AddChild(warehouse);
        marker.Mesh=new CylinderMesh{TopRadius=.367f,BottomRadius=.367f,Height=.021f,
            Material=new StandardMaterial3D{AlbedoColor=new("ffbc50"),ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};
        AddChild(marker);marker.Visible=false;
        destination.Billboard=BaseMaterial3D.BillboardModeEnum.Enabled;
        destination.PixelSize=.0035f;destination.FontSize=60;destination.OutlineSize=12;
        destination.Modulate=new("ffde98");destination.Visible=false;AddChild(destination);
        Sync(v);
    }
    public void Mark(MarketHall h,Cell? cell,string label){
        bool show=cell is Cell c&&h.Contains(c);
        marker.Visible=destination.Visible=show;
        if(!show)return;
        var p=h.Local(cell!.Value);
        marker.Position=new(p.X+.5f,.047f,p.Z+.5f);
        destination.Position=new(p.X+.5f,1.95f,p.Z+.5f);destination.Text=label;
    }
    internal Cell Pick(Valley v,Vector3 origin,Vector3 ray,Cell floor){
        if(!Cutaway&&v.Hall.Indoors(floor))return v.Hall.Door;
        Cell result=floor;
        var o=ToLocal(origin);var d=Basis.Inverse()*ray;
        float limit=-o.Y/d.Y;
        foreach(var (box,cell) in targets){
            if(WorldView.HitVolume(box,o,d,ref limit))result=cell;
        }
        return result;
    }

    // One representative model per pack in small loads. Larger stocks are bounded batches.
    void Stack(Node3D owner,IEnumerable<BasketLine> lines,Vector3 start,int columns,int rows,int limit,float scale,ref string cache){
        var key=columns+"_"+rows+"_"+scale.ToString(System.Globalization.CultureInfo.InvariantCulture)+"_"+string.Join(',',lines.Select(l=>l.Key+":"+l.Units));
        if(key==cache)return;
        cache=key;
        foreach(Node old in owner.GetChildren())if(old!=frame){owner.RemoveChild(old);old.QueueFree();}
        int n=0;
        var stackHeights=new float[columns*rows];
        foreach(var line in lines){
            int count=Math.Min(limit-n,line.Units);if(count<=0)continue;
            var batch=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=models[line.Key],InstanceCount=count};
            for(int i=0;i<count;i++,n++){
                int slot=n%stackHeights.Length;
                var pos=start+new Vector3((n%columns)*.232f,0,(n/columns%rows)*.31f)*scale;
                var bounds=models[line.Key].GetAabb();
                var shape=bounds.Size;
                float fit=scale*Mathf.Min(1,Mathf.Min(.232f/Mathf.Max(.001f,shape.X),.31f/Mathf.Max(.001f,shape.Z)));
                pos.Y+=stackHeights[slot]-bounds.Position.Y*fit;
                pos.X-=bounds.GetCenter().X*fit;
                pos.Z-=bounds.GetCenter().Z*fit;
                batch.SetInstanceTransform(i,new Transform3D(Basis.Identity.Scaled(Vector3.One*fit),pos));
                stackHeights[slot]+=shape.Y*fit;
            }
            owner.AddChild(new MultiMeshInstance3D{Multimesh=batch,VisibilityRangeEnd=32});
        }
    }
    void Sync(Valley v){
        revision=v.Revision;
        List<BasketLine> reserve=[];
        foreach(var (key,view) in stock){
            int count=v.OnDisplay(key),shown=Math.Min(count,view.Multimesh.InstanceCount);
            view.Multimesh.VisibleInstanceCount=shown;
            if(count>shown)reserve.Add(new(key,count-shown));
        }
        Stack(warehouse,reserve,new(45.44f,.155f,8.85f),14,5,210,1,ref reserveKey);
        trolley.Visible=v.Cart!=null;
        if(v.Cart is {} cart){
            if(cart.Size!=cartType){
                cartType=cart.Size;
                PositionAxles(wheels,cart.Size);
            }
            frame.Mesh=frames[cart.Size];
            bool hand=cart.Size==CartSize.Handkorb;
            Stack(trolley,cart.Lines,hand?new(-.1f,.0485f,-.066f):new(-.146f,.2285f,-.194f),3,hand?2:3,18,hand?.43f:.63f,ref loadKey);
        }
        InTrolley=v.Cart?.Lines.Sum(l=>l.Units)??0;
        var order=v.PendingPurchase;
        int offset=order==null?0:order.Delivered+order.OnBoard;
        Packages=order is {InHall:true}?order.Total()-offset:0;
        release.Text=Packages==0?"ABHOLUNG":$"ABHOLUNG  ·  {Packages} Stk.";
        var rows=Packages==0?Array.Empty<BasketLine>():order!.Slice(offset,Packages).Select(p=>new BasketLine(p.Line.Key,p.Count)).ToArray();
        Stack(parcels,rows,new(43.24f,.8965f,8.32f),3,8,72,1,ref dispatchKey);
    }
    // Looking along an aisle keeps the outer walls and skylight in view.
    // The logical cutaway remains active for picking beneath the roof.
    internal static bool InAisle(Vector3 camera,Vector3 target)=>
        camera.X is >43.8f and <61.24f&&camera.Z is >-11.27f and <7.18f&&camera.Y<3.86f&&
        target.X is >43.56f and <61.46f&&target.Z is >-11.38f and <7.28f;

    internal void ShowHall(Valley v,Vector3 eye,Vector3 aim,float light,float dt,Person actor){
        if(revision!=v.Revision)Sync(v);
        var target=ToLocal(aim);var camera=ToLocal(eye);
        bool interior=target.X is >42.4f and <62.2f&&target.Z>v.Hall.LimitZ&&target.Z<12;
        shell.Visible=!interior&&!v.Hall.Indoors(v.Player.At)&&
            !(camera.X is >43 and <62&&camera.Z is >-12 and <12&&camera.Y<5.2f);
        bool indoors=InAisle(camera,target);
        envelope.Visible=shell.Visible||indoors;
        fixtures.Visible=!shell.Visible||target.Z<=-12&&target.Z>=v.Hall.LimitZ-1||camera.DistanceSquaredTo(new(52,1,0))<34*34;
        Signs(v,camera,target);
        foreach(var lamp in lamps)lamp.LightEnergy=indoors?1.07f+.33f*(1-light):.31f+.99f*(1-light);
        bool sliding=false;
        // The glass doors open for the farm and for every customer from the village.
        for(int i=0;i<v.S.People.Count;i++){
            var a=v.S.People[i];if(i==1&&!v.HelperPresent||i>=2&&v.Indoors(a))continue;
            Vector3 p=ToLocal(WorldView.Locate(a));
            if(Math.Abs(p.X-43.5f)<2.57f&&Math.Abs(p.Z-2)<1.76f)sliding=true;
        }
        Aperture=Mathf.MoveToward(Aperture,sliding?1:0,dt==0?1:dt*2.18f);
        float travel=Mathf.SmoothStep(0,1,Aperture);
        for(int i=0;i<2;i++)doors[i].Position=new(43.5f,0,2+(i==0?-1:1)*(.5f+.958f*travel));
        bool ready=Packages>0||v.PendingPurchase is {InHall:true,Carrier:>=0} o&&v.S.People[o.Carrier].At==v.Hall.Dock;
        gate.Position=new(43.87f,Mathf.MoveToward(gate.Position.Y,ready?1.99f:.9f,dt==0?4:dt*3),9.46f);
        if(v.Cart is not {} cart)return;
        if(!v.Hall.Indoors(v.Player.At)){
            trolley.Position=new(44.38f,.013f,.45f);trolley.Rotation=Vector3.Zero;Roll(cart.Size);return;
        }
        bool hand=cart.Size==CartSize.Handkorb;
        // In the line at the till the trolley stands at the right hand of the line, clear of the customer ahead.
        // The line gives the direction. The figure may still be turning towards it.
        int place=v.TillPlace(0);
        if(!hand&&place>0&&v.Player.Next==null&&v.Player.At==v.TillSpot(place)){
            var ahead=(WorldView.Grid(v.TillSpot(place-1))-WorldView.Grid(v.TillSpot(place))).Normalized();
            trolley.GlobalBasis=new Basis(Vector3.Up.Cross(ahead),Vector3.Up,ahead);
            trolley.GlobalPosition=WorldView.Locate(v.Player)+ahead.Cross(Vector3.Up)*.64f+ahead*.12f+Vector3.Up*.013f;
            Roll(cart.Size);return;
        }
        trolley.GlobalBasis=actor.GlobalBasis;
        var offset=actor.GlobalBasis*(hand?new Vector3(.39f,.444f,.155f):new Vector3(0,.013f,.665f));
        var lead=WorldView.Locate(v.Player)+offset;
        if(!hand&&!v.Map.Free(new(Mathf.FloorToInt(lead.X),Mathf.FloorToInt(lead.Z)))){
            offset=actor.GlobalBasis*new Vector3(0,.013f,-.53f);
            trolley.GlobalBasis=actor.GlobalBasis*new Basis(Vector3.Up,Mathf.Pi);
        }
        trolley.GlobalPosition=WorldView.Locate(v.Player)+offset;
        Roll(cart.Size);
    }
}
