using Godot;  // ↳ Importiert Godot
namespace Tal;  // ↳ Ordnet die Typen dem Namensraum Tal zu

public static partial class Architecture  // ↳ Definiert die Klasse Architecture
{  // ↳ Beginn von Architecture
    static ArrayMesh? shelving,packingBench,intake;  // ↳ Legt shelving, packingBench, intake vom Typ ArrayMesh? an
    static readonly Dictionary<SupplyKind,ArrayMesh> retailMeshes=[];  // ↳ Initialisiert retailMeshes mit []
    // The front counter stays free for village sales. Each facing on the back rack
    // represents one real pack. Larger stocks stay in the store's reserve.
    internal static void ShopFloor(Node3D shop,Valley valley){  // ↳ Definiert die Aktion ShopFloor
        if(shelving==null){  // ↳ Führt den Zweig aus, wenn shelving==null
            var b=new Builder();b.ShopFittings();shelving=b.Finish();  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
            b=new();b.Bench();packingBench=b.Finish();  // ↳ Setzt b auf eine neue Instanz mit ()
        }  // ↳ Ende von Bedingung shelving==null
        shop.AddChild(new MeshInstance3D{Mesh=shelving,Name="Fachmarkt"});  // ↳ Hängt new MeshInstance3D{Mesh=shelving… in den Szenenbaum ein
        Sign(shop,"GARTEN   +   HOF",new(-.69f,2.008f,-.535f),.202f,Colors.White);  // ↳ Ruft Sign auf
        Sign(shop,"ABHOLUNG",new(1.45f,1.98f,-.529f),.162f,new Color("ffe6bc"));  // ↳ Ruft Sign auf
        var bench=new MeshInstance3D{Mesh=packingBench,Name="Klappe",Position=new(1.453f,.835f,-.658f)};  // ↳ Initialisiert bench mit ein neues Objekt vom Typ MeshInstance3D
        shop.AddChild(bench);  // ↳ Hängt bench in den Szenenbaum ein
        int index=0;  // ↳ Initialisiert index mit 0
        foreach(var group in Valley.RangeGoods.Values.Where(p=>p.Kind<=SupplyKind.Bauteile).GroupBy(p=>p.Kind)){  // ↳ Verarbeitet jedes group aus Valley.RangeGoods.Values.Where(p=>p.Kind<…
            int samples=Math.Min(16,group.Sum(p=>Math.Min(3,valley.OnShelf(p.Key))));  // ↳ Initialisiert samples mit den kleineren Wert aus (16,group.Sum(p=>Math.Min(3,valley.OnShelf…
            ShelfUnits(shop,group.Key,samples,index++);  // ↳ Ruft ShelfUnits auf
        }  // ↳ Ende von Schleife über Valley.RangeGoods.Values…
        var pending=valley.PendingPurchase;  // ↳ Initialisiert pending mit valley.PendingPurchase
        int n=pending is not {FromShop:true,InHall:false}?0:pending.Total()-pending.Delivered-pending.OnBoard;  // ↳ Initialisiert n mit je nach pending is not… entweder 0 oder pending.Total(…
        if(n==0)return;  // ↳ Beendet den Aufruf, falls n==0
        var packed=new Builder();packed.Parcel(n);  // ↳ Initialisiert packed mit ein neues Objekt vom Typ Builder
        shop.AddChild(new MeshInstance3D{Mesh=packed.Finish(),Name="BezahlteWare"});  // ↳ Hängt new MeshInstance3D{Mesh=packed… in den Szenenbaum ein
        Sign(shop,$"{n} STK",new(1.45f,1.117f,-.325f),.095f,new Color("212923"));  // ↳ Ruft Sign auf
    }  // ↳ Ende von ShopFloor
    static void ShelfUnits(Node3D shop,SupplyKind kind,int n,int bay){  // ↳ Definiert die Aktion ShelfUnits
        if(n==0)return;  // ↳ Beendet den Aufruf, falls n==0
        if(!retailMeshes.TryGetValue(kind,out var model)){  // ↳ Führt den Zweig aus, wenn !retailMeshes.TryGetValue(kind,out var…
            var b=new Builder();b.Package(kind);retailMeshes.Add(kind,model=b.Finish());  // ↳ Initialisiert b mit ein neues Objekt vom Typ Builder
        }  // ↳ Ende von Bedingung !retailMeshes.TryGetValue(kind…
        var batch=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,Mesh=model,InstanceCount=n};  // ↳ Initialisiert batch mit ein neues Objekt vom Typ MultiMesh
        for(int i=0;i<n;i++){  // ↳ Wiederholt den Schritt, solange i<n
            var p=new Vector3(-2.082f+bay*.575f+i%4*.125f,.46f+i/4*.35f,-.78f);  // ↳ Initialisiert p mit ein neues Objekt vom Typ Vector3
            batch.SetInstanceTransform(i,new Transform3D(Basis.Identity,p));  // ↳ Ruft batch.SetInstanceTransform auf
        }  // ↳ Ende von Zählschleife
        shop.AddChild(new MultiMeshInstance3D{Name="Sortiment"+bay,Multimesh=batch,VisibilityRangeEnd=60});  // ↳ Hängt new MultiMeshInstance3D{Name… in den Szenenbaum ein
    }  // ↳ Ende von ShelfUnits
    internal static void AddIntake(Node3D model,bool open){  // ↳ Definiert die Aktion AddIntake
        if(intake==null){var b=new Builder();b.Intake();intake=b.Finish();}  // ↳ Führt den Zweig aus, wenn intake==null
        model.AddChild(new MeshInstance3D{Name="Regenventil",Mesh=intake,Position=new(-.33f,1.738f,.098f),  // ↳ Hängt new MeshInstance3D{Name… in den Szenenbaum ein
            Rotation=new(0,0,open?0:Mathf.Pi*.5f)});  // ↳ Setzt Rotation auf eine neue Instanz mit (0,0,open?0:Mathf.Pi*.5f)
    }  // ↳ Ende von AddIntake
    sealed partial class Builder  // ↳ Definiert die Klasse Builder
    {  // ↳ Beginn von Builder
        public void Intake(){  // ↳ Definiert die Aktion Intake
            Turn(new(0,0,-.076f),new(0,0,.065f),.035f,.035f,brass);  // ↳ Ruft Turn auf
            Turn(new(0,-.131f,.065f),new(0,.131f,.065f),.025f,.025f,new Color("cf5539"));  // ↳ Ruft Turn auf
        }  // ↳ Ende von Intake
        public void ShopFittings(){  // ↳ Definiert die Aktion ShopFittings
            Box(0,1.13f,-1.064f,4.421f,2.16f,.067f,new("284844"),Coat.Iron);  // ↳ Ruft Box auf
            Box(0,2.0f,-.78f,4.425f,.33f,.437f,new("215247"),Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<=5;i++)Box(-2.166f+i*.575f,.99f,-.792f,.034f,1.81f,.469f,graphite,Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<=5
            for(int i=0;i<4;i++){  // ↳ Wiederholt den Schritt, solange i<4
                Box(-.728f,.435f+i*.35f,-.78f,2.881f,.05f,.487f,oak);  // ↳ Ruft Box auf
                Box(-.728f,.446f+i*.35f,-.527f,2.881f,.057f,.02f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(1.45f,.411f,-.764f,1.32f,.804f,.674f,graphite,Coat.Iron);  // ↳ Ruft Box auf
            Box(1.45f,.829f,-.777f,1.41f,.045f,.785f,oak);  // ↳ Ruft Box auf
            Box(-1.875f,1.146f,.485f,.416f,.329f,.077f,iron,Coat.Iron);  // ↳ Ruft Box auf
            Box(-1.875f,1.157f,.533f,.371f,.245f,.018f,window,Coat.Glass);  // ↳ Ruft Box auf
            Turn(new(-1.875f,.768f,.489f),new(-1.875f,1.07f,.489f),.035f,.035f,iron);  // ↳ Ruft Turn auf
        }  // ↳ Ende von ShopFittings
        public void Bench(){  // ↳ Definiert die Aktion Bench
            Box(0,.472f,.349f,1.29f,.95f,.054f,aluminium,Coat.Iron);  // ↳ Ruft Box auf
            for(int i=0;i<12;i++)Box(0,.051f+i*.075f,.384f,1.26f,.061f,.029f,new("507471"),Coat.Iron);  // ↳ Wiederholt den Schritt, solange i<12
            Box(0,.075f,.424f,.362f,.041f,.058f,brass,Coat.Iron);  // ↳ Ruft Box auf
        }  // ↳ Ende von Bench
        public void Parcel(int count){  // ↳ Definiert die Aktion Parcel
            for(int i=0;i<Math.Min(4,count);i++){  // ↳ Wiederholt den Schritt, solange i<Math.Min(4,count)
                float x=1.45f+(i%2-.5f)*.526f,y=1.016f+(i/2)*.34f;  // ↳ Legt x, y vom Typ float an
                Box(x,y,-.661f,.496f,.308f,.46f,new("bc864b"));  // ↳ Ruft Box auf
                Box(x,y,-.661f,.059f,.318f,.473f,new("edd5a1"));  // ↳ Ruft Box auf
            }  // ↳ Ende von Zählschleife
            Box(1.45f,1.11f,-.356f,.459f,.163f,.029f,new("fff2d6"));  // ↳ Ruft Box auf
        }  // ↳ Ende von Parcel
        public void Package(SupplyKind kind){  // ↳ Definiert die Aktion Package
            string colour=kind switch{SupplyKind.Saatgut=>"b0bf52",SupplyKind.Küche=>"a5dada",  // ↳ Initialisiert colour mit den passenden Fall für kind
                SupplyKind.Bauteile=>"d6a951",SupplyKind.Tierbedarf=>"c97b4d",_=>"638566"};  // ↳ Für SupplyKind.Bauteile gilt "d6a951"
            if(kind==SupplyKind.Küche){  // ↳ Führt den Zweig aus, wenn kind==SupplyKind.Küche
                Turn(Vector3.Zero,new(0,.186f,0),.052f,.052f,new(colour),Coat.Glass,8);  // ↳ Ruft Turn auf
                Turn(new(0,.186f,0),new(0,.211f,0),.054f,.054f,brass,Coat.Iron,8);return;  // ↳ Ruft Turn auf
            }  // ↳ Ende von Bedingung kind==SupplyKind.Küche
            Box(0,.11f,0,.105f,.22f,.122f,new(colour));  // ↳ Ruft Box auf
            Box(0,.14f,.062f,.086f,.061f,.006f,new("f8efd2"));  // ↳ Ruft Box auf
        }  // ↳ Ende von Package
    }  // ↳ Ende von Builder
}  // ↳ Ende von Architecture
public partial class WorldView  // ↳ Definiert die Klasse WorldView
{  // ↳ Beginn von WorldView
    internal bool ParcelAt(int id)=>view[id].model.HasNode("BezahlteWare");  // ↳ ParcelAt liefert view[id].model.HasNode("BezahlteWare")
    internal bool Bulb(int id)=>view[id].model.GetNode<OmniLight3D>("Light").Visible;  // ↳ Bulb liefert view[id].model.GetNode<OmniLight3D>…
    internal float TapAngle(int id)=>view[id].model.GetNode<MeshInstance3D>("Regenventil").Rotation.Z;  // ↳ TapAngle liefert view[id].model.GetNode<MeshInstance3D>…
    MeshInstance3D? pickupHatch;  // ↳ Legt pickupHatch vom Typ MeshInstance3D? an
    void MoveHatch(Valley v){  // ↳ Definiert die Aktion MoveHatch
        if(pickupHatch==null)return;  // ↳ Beendet den Aufruf, falls pickupHatch==null
        float z=0;  // ↳ Initialisiert z mit 0
        if(v.PendingPurchase is {Carrier:>=0,InHall:false,FromShop:true} o&&v.S.People[o.Carrier] is {} actor&&actor.Work>0&&  // ↳ Setzt z auf Mathf.Sin(Mathf.Pi*(float)Math.Clamp(actor…, falls v.PendingPurchase is {Carrier:>=0…
            actor.Jobs.FirstOrDefault() is {Tool:"collect_goods"} job)  // ↳ Ruft actor.Jobs.FirstOrDefault auf
            z=Mathf.Sin(Mathf.Pi*(float)Math.Clamp(actor.Work/Valley.Length(job),0,1));  // ↳ Setzt z auf Mathf.Sin(Mathf.Pi*(float)Math.Clamp(actor…
        // Sliding shutter lifts only while the person actually loads goods.
        pickupHatch.Position=new(1.453f,.835f+z*.82f,-.658f);  // ↳ Setzt pickupHatch.Position auf eine neue Instanz mit (1.453f,.835f+z*.82f,-.658f)
    }  // ↳ Ende von MoveHatch
}  // ↳ Ende von WorldView
public partial class Person  // ↳ Definiert die Klasse Person
{  // ↳ Beginn von Person
    int cargoOffset=-1;  // ↳ Initialisiert cargoOffset mit -1
    CollectOrder? parcelOrder;  // ↳ Legt parcelOrder vom Typ CollectOrder? an
    internal void Packages(CollectOrder o,bool big){  // ↳ Definiert die Aktion Packages
        basketScale=big?1.19f:1;  // ↳ Setzt basketScale auf je nach big entweder 1.19f oder 1
        if(loadedKind=="store"&&parcelOrder==o&&cargoOffset==o.Delivered&&loadedUnits==o.OnBoard)return;  // ↳ Beendet den Aufruf, falls loadedKind=="store"&&parcelOrder=…
        parcelOrder=o;cargoOffset=o.Delivered;loadedKind="store";  // ↳ Setzt parcelOrder auf o
        int n=0;  // ↳ Initialisiert n mit 0
        parcelGrams=0;  // ↳ Bei der nächsten Teilfahrt das vorige Gewicht vollständig entfernen
        foreach(var (line,_,count) in o.Slice(o.Delivered,o.OnBoard)){  // ↳ Nur tatsächlich aufgeladene Packungen wiegen
            parcelGrams+=Valley.RangeGoods[line.Key].Grams*count;  // ↳ Saat und schwere Säcke bei gleicher Stückzahl unterscheiden
            for(int i=0;i<count;i++)contents[n++]="pack."+line.Key;  // ↳ Wiederholt den Schritt, solange i<count
        }  // ↳ Der unberührte Rest am Markt bleibt aus der Ladung heraus
        FillBaskets(n);  // ↳ Ruft FillBaskets mit n auf
    }  // ↳ Ende von Packages
    // A household carries the packs it took from the racks of the garden centre.
    internal void MarketBasket(IReadOnlyList<string> packs){  // ↳ Definiert die Aktion MarketBasket
        string kind="hall."+string.Join('+',packs);  // ↳ Initialisiert kind mit "hall."+string.Join('+',packs)
        basketScale=1;  // ↳ Setzt basketScale auf 1
        if(loadedKind==kind&&loadedUnits==packs.Count)return;  // ↳ Beendet den Aufruf, falls loadedKind==kind&&loadedUnits==packs…
        loadedKind=kind;parcelOrder=null;  // ↳ Setzt loadedKind auf kind
        for(int i=0;i<packs.Count;i++)contents[i]="pack."+packs[i];  // ↳ Wiederholt den Schritt, solange i<packs.Count
        FillBaskets(packs.Count);  // ↳ Ruft FillBaskets mit packs.Count auf
    }  // ↳ Ende von MarketBasket
    static void PackageShape(Skin batch,string good,int i){  // ↳ Definiert die Aktion PackageShape
        var kind=Valley.RangeGoods[good[5..]].Kind;  // ↳ Initialisiert kind mit Valley.RangeGoods[good[5..]].Kind
        float x=(i%3-1)*87,z=(i/3%2-.5f)*86,y=10+(i/6)*120;  // ↳ Legt x, z, y vom Typ float an
        if(kind==SupplyKind.Küche){batch.Preserve(x,y,z,false);return;}  // ↳ Führt den Zweig aus, wenn kind==SupplyKind.Küche
        string tint=kind switch{SupplyKind.Garten=>"6a8646",SupplyKind.Tierbedarf=>"ce9e56",SupplyKind.Saatgut=>"b8c558",_=>"ad7956"};  // ↳ Initialisiert tint mit den passenden Fall für kind
        batch.Form(tint,new(y,32,28,z,x),new(y+68,40,33,z,x),new(y+108,35,12,z,x));  // ↳ Ruft batch.Form auf
        batch.Form("ffedc8",new(y+33,40,34,z,x),new(y+61,41,34,z,x));  // ↳ Ruft batch.Form auf
    }  // ↳ Ende von PackageShape
}  // ↳ Ende von Person
