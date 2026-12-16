using Godot;
namespace Tal;

public static partial class Architecture
{
    static ArrayMesh? shelving,packingBench,intake;
    static readonly Dictionary<SupplyKind,ArrayMesh> retailMeshes=[];
    // The front counter stays free for village sales. Each facing on the back rack
    // represents one real pack. Larger stocks stay in the store's reserve.
    internal static void ShopFloor(Node3D shop,Valley valley){
        if(shelving==null){
            var b=new Builder();b.ShopFittings();shelving=b.Finish();
            b=new();b.Bench();packingBench=b.Finish();
        }
        shop.AddChild(new MeshInstance3D{Mesh=shelving,Name="Fachmarkt"});
        Sign(shop,"GARTEN   +   HOF",new(-.69f,2.008f,-.535f),.202f,Colors.White);
        Sign(shop,"ABHOLUNG",new(1.45f,1.98f,-.529f),.162f,new Color("ffe6bc"));
        var bench=new MeshInstance3D{Mesh=packingBench,Name="Klappe",Position=new(1.453f,.835f,-.658f)};
        shop.AddChild(bench);
        int index=0;
        foreach(var group in Valley.RangeGoods.Values.Where(p=>p.Kind<=SupplyKind.Bauteile).GroupBy(p=>p.Kind)){
            int samples=Math.Min(16,group.Sum(p=>Math.Min(3,valley.OnShelf(p.Key))));
            ShelfUnits(shop,group.Key,samples,index++);
        }
        var pending=valley.PendingPurchase;
        int n=pending is not {FromShop:true,InHall:false}?0:pending.Total()-pending.Delivered-pending.OnBoard;
        if(n==0)return;
        var packed=new Builder();packed.Parcel(n);
        shop.AddChild(new MeshInstance3D{Mesh=packed.Finish(),Name="BezahlteWare"});
        Sign(shop,$"{n} STK",new(1.45f,1.117f,-.325f),.095f,new Color("212923"));
    }
    static void ShelfUnits(Node3D shop,SupplyKind kind,int n,int bay){
        if(n==0)return;
        if(!retailMeshes.TryGetValue(kind,out var model)){
            var b=new Builder();b.Package(kind);retailMeshes.Add(kind,model=b.Finish());
        }
        var batch=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=model,InstanceCount=n};
        for(int i=0;i<n;i++){
            var p=new Vector3(-2.082f+bay*.575f+i%4*.125f,.46f+i/4*.35f,-.78f);
            batch.SetInstanceTransform(i,new Transform3D(Basis.Identity,p));
        }
        shop.AddChild(new MultiMeshInstance3D{Name="Sortiment"+bay,Multimesh=batch,VisibilityRangeEnd=60});
    }
    internal static void AddIntake(Node3D model,bool open){
        if(intake==null){var b=new Builder();b.Intake();intake=b.Finish();}
        model.AddChild(new MeshInstance3D{Name="Regenventil",Mesh=intake,Position=new(-.33f,1.738f,.098f),
            Rotation=new(0,0,open?0:Mathf.Pi*.5f)});
    }
    sealed partial class Builder
    {
        public void Intake(){
            Turn(new(0,0,-.076f),new(0,0,.065f),.035f,.035f,brass);
            Turn(new(0,-.131f,.065f),new(0,.131f,.065f),.025f,.025f,new Color("cf5539"));
        }
        public void ShopFittings(){
            Box(0,1.13f,-1.064f,4.421f,2.16f,.067f,new("284844"),Coat.Iron);
            Box(0,2.0f,-.78f,4.425f,.33f,.437f,new("215247"),Coat.Iron);
            for(int i=0;i<=5;i++)Box(-2.166f+i*.575f,.99f,-.792f,.034f,1.81f,.469f,graphite,Coat.Iron);
            for(int i=0;i<4;i++){
                Box(-.728f,.435f+i*.35f,-.78f,2.881f,.05f,.487f,oak);
                Box(-.728f,.446f+i*.35f,-.527f,2.881f,.057f,.02f,aluminium,Coat.Iron);
            }
            Box(1.45f,.411f,-.764f,1.32f,.804f,.674f,graphite,Coat.Iron);
            Box(1.45f,.829f,-.777f,1.41f,.045f,.785f,oak);
            Box(-1.875f,1.146f,.485f,.416f,.329f,.077f,iron,Coat.Iron);
            Box(-1.875f,1.157f,.533f,.371f,.245f,.018f,window,Coat.Glass);
            Turn(new(-1.875f,.768f,.489f),new(-1.875f,1.07f,.489f),.035f,.035f,iron);
        }
        public void Bench(){
            Box(0,.472f,.349f,1.29f,.95f,.054f,aluminium,Coat.Iron);
            for(int i=0;i<12;i++)Box(0,.051f+i*.075f,.384f,1.26f,.061f,.029f,new("507471"),Coat.Iron);
            Box(0,.075f,.424f,.362f,.041f,.058f,brass,Coat.Iron);
        }
        public void Parcel(int count){
            for(int i=0;i<Math.Min(4,count);i++){
                float x=1.45f+(i%2-.5f)*.526f,y=1.016f+(i/2)*.34f;
                Box(x,y,-.661f,.496f,.308f,.46f,new("bc864b"));
                Box(x,y,-.661f,.059f,.318f,.473f,new("edd5a1"));
            }
            Box(1.45f,1.11f,-.356f,.459f,.163f,.029f,new("fff2d6"));
        }
        public void Package(SupplyKind kind){
            string colour=kind switch{SupplyKind.Saatgut=>"b0bf52",SupplyKind.Küche=>"a5dada",
                SupplyKind.Bauteile=>"d6a951",SupplyKind.Tierbedarf=>"c97b4d",_=>"638566"};
            if(kind==SupplyKind.Küche){
                Turn(Vector3.Zero,new(0,.186f,0),.052f,.052f,new(colour),Coat.Glass,8);
                Turn(new(0,.186f,0),new(0,.211f,0),.054f,.054f,brass,Coat.Iron,8);return;
            }
            Box(0,.11f,0,.105f,.22f,.122f,new(colour));
            Box(0,.14f,.062f,.086f,.061f,.006f,new("f8efd2"));
        }
    }
}
public partial class WorldView
{
    internal bool ParcelAt(int id)=>view[id].model.HasNode("BezahlteWare");
    internal bool Bulb(int id)=>view[id].model.GetNode<OmniLight3D>("Light").Visible;
    internal float TapAngle(int id)=>view[id].model.GetNode<MeshInstance3D>("Regenventil").Rotation.Z;
    MeshInstance3D? pickupHatch;
    void MoveHatch(Valley v){
        if(pickupHatch==null)return;
        float z=0;
        if(v.PendingPurchase is {Carrier:>=0,InHall:false,FromShop:true} o&&v.S.People[o.Carrier] is {} actor&&actor.Work>0&&
            actor.Jobs.FirstOrDefault() is {Tool:"collect_goods"} job)
            z=Mathf.Sin(Mathf.Pi*(float)Math.Clamp(actor.Work/Valley.Length(job),0,1));
        // Sliding shutter lifts only while the person actually loads goods.
        pickupHatch.Position=new(1.453f,.835f+z*.82f,-.658f);
    }
}
public partial class Person
{
    int cargoOffset=-1;
    CollectOrder? parcelOrder;
    internal void Packages(CollectOrder o,bool big){
        basketScale=big?1.19f:1;
        if(loadedKind=="store"&&parcelOrder==o&&cargoOffset==o.Delivered&&loadedUnits==o.OnBoard)return;
        parcelOrder=o;cargoOffset=o.Delivered;loadedKind="store";
        int n=0;
        foreach(var (line,_,count) in o.Slice(o.Delivered,o.OnBoard))
            for(int i=0;i<count;i++)contents[n++]="pack."+line.Key;
        FillBaskets(n);
    }
    // A household carries the packs it took from the racks of the garden centre.
    internal void MarketBasket(IReadOnlyList<string> packs){
        string kind="hall."+string.Join('+',packs);
        basketScale=1;
        if(loadedKind==kind&&loadedUnits==packs.Count)return;
        loadedKind=kind;parcelOrder=null;
        for(int i=0;i<packs.Count;i++)contents[i]="pack."+packs[i];
        FillBaskets(packs.Count);
    }
    static void PackageShape(Skin batch,string good,int i){
        var kind=Valley.RangeGoods[good[5..]].Kind;
        float x=(i%3-1)*87,z=(i/3%2-.5f)*86,y=10+(i/6)*120;
        if(kind==SupplyKind.Küche){batch.Preserve(x,y,z,false);return;}
        string tint=kind switch{SupplyKind.Garten=>"6a8646",SupplyKind.Tierbedarf=>"ce9e56",SupplyKind.Saatgut=>"b8c558",_=>"ad7956"};
        batch.Form(tint,new(y,32,28,z,x),new(y+68,40,33,z,x),new(y+108,35,12,z,x));
        batch.Form("ffedc8",new(y+33,40,34,z,x),new(y+61,41,34,z,x));
    }
}
